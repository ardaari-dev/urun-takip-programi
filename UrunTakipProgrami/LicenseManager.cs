using FireSharp.Response;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Management;
using System.Threading.Tasks;

namespace UrunTakipProgrami
{
    public static class LicenseManager
    {
        /*
         * Lisans dosyasını herkes için erişilebilir ve
         * silinmesi zor bir yerde tutmak için CommonApplicationData kullanılıyor.
         * Örnek: C:\ProgramData\PixelEnvanter\license.json
         */
        public static readonly string LicenseFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "PixelEnvanter");

        public static readonly string LicenseFile =
            Path.Combine(LicenseFolder, "license.json");

        // Local lisans dosyası var mı kontrolü
        public static bool HasLocalLicense() => File.Exists(LicenseFile);

        /*
         * Bilgisayardaki license.json dosyasını okur.
         * Dosya yoksa veya bozuksa null döner.
         * Program ilk açılışta bunu kullanır.
         */
        public static LocalLicense ReadLocal()
        {
            try
            {
                return HasLocalLicense()
                    ? JsonConvert.DeserializeObject<LocalLicense>(File.ReadAllText(LicenseFile))
                    : null;
            }
            catch
            {
                return null;
            }
        }

        /*
         * Lisans ilk kez doğrulandığında veya aktif edildiğinde
         * lisans anahtarı + HWID bilgisi lokal dosyaya yazılır.
         */
        public static void SaveLocal(string licenseKey)
        {
            if (!Directory.Exists(LicenseFolder))
                Directory.CreateDirectory(LicenseFolder);

            var local = new LocalLicense
            {
                LicenseKey = licenseKey,
                HWID = GetHWID(),
                ActivatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            File.WriteAllText(
                LicenseFile,
                JsonConvert.SerializeObject(local, Formatting.Indented)
            );
        }

        // Lisans geçersiz olursa veya süresi dolarsa local dosya silinir
        public static void DeleteLocalLicense()
        {
            if (File.Exists(LicenseFile))
                File.Delete(LicenseFile);
        }

        /*
         * Cihazı benzersiz tanımlamak için HWID üretilir.
         * Önce CPU ID denenir.
         * Eğer alınamazsa Anakart seri numarası denenir.
         * Amaç: mümkün olduğunca sabit bir kimlik elde etmek.
         */
        public static string GetHWID()
        {
            string cpuId = "";

            try
            {
                using (var searcher =
                    new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
                {
                    foreach (var item in searcher.Get())
                    {
                        cpuId = item["ProcessorId"]?.ToString() ?? "UNKNOWN";
                        break;
                    }
                }

                // CPU ID yoksa anakart seri numarasına düş
                if (string.IsNullOrEmpty(cpuId) || cpuId == "UNKNOWN")
                {
                    using (var searcher =
                        new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard"))
                    {
                        foreach (var item in searcher.Get())
                        {
                            cpuId = item["SerialNumber"]?.ToString() ?? "UNKNOWN";
                            break;
                        }
                    }
                }
            }
            catch
            {
                cpuId = "STABLE_ID_ERROR";
            }

            // HashCode kullanılmıyor çünkü sistemler arası değişebilir
            return cpuId.Trim();
        }

        /*
         * Program her açıldığında çağrılan ana lisans doğrulama metodu.
         * Bütün kararlar buradan çıkar.
         */
        public static async Task<LicenseResult> ValidateAsync()
        {
            // Önce local lisans var mı bakılır
            var local = ReadLocal();
            if (local == null)
                return LicenseResult.NotFound;

            // Firebase'den lisans bilgileri çekilir
            var response =
                await FireBaseService.client.GetAsync($"licenses/key/{local.LicenseKey}");

            if (response == null || response.Body == "null")
                return LicenseResult.NotFound;

            dynamic lic = JsonConvert.DeserializeObject<dynamic>(response.Body);

            /*
             * Lisans pasifse (panelden kapatılmışsa)
             * kullanıcı ne yaparsa yapsın çalışmaz
             */
            bool isActive = lic.isActive != null && (bool)lic.isActive;
            if (!isActive)
                return LicenseResult.Passive;

            string type = lic.licenseType?.ToString().ToLower() ?? "";
            string dbHwid = lic.hwid?.ToString();

            /*
             * HWID kontrolü:
             * - Firebase'de HWID yoksa: ilk çalışan cihaz bu lisansı sahiplenir
             * - Varsa ve farklıysa: lisans başka cihazda kullanılıyor
             */
            if (string.IsNullOrEmpty(dbHwid))
            {
                await FireBaseService.client.UpdateAsync(
                    $"licenses/key/{local.LicenseKey}",
                    new { hwid = local.HWID }
                );
            }
            else if (dbHwid != local.HWID)
            {
                return LicenseResult.HwidMismatch;
            }

            // Süresiz lisans ise burada iş biter
            if (type == "lifetime")
                return LicenseResult.Valid;

            // Süreli lisans ise tarih mantığına geçilir
            return await ProcessTimedLicense(local.LicenseKey, lic);
        }

        /*
         * Süreli lisansların tüm tarih ve süre mantığı burada yönetilir.
         * Aktivasyon bazlı ve sabit tarihli lisanslar bu metottan geçer.
         */
        private static async Task<LicenseResult> ProcessTimedLicense(
            string key,
            dynamic lic)
        {
            string startStr = lic.startDate?.ToString();
            string endStr = lic.endDate?.ToString();
            bool isExpiredInDb =
                lic.isExpired != null && (bool)lic.isExpired;

            /*
             * Eğer:
             * - Başlangıç tarihi yoksa
             * - Bitiş tarihi yoksa
             * - Lisans expired kalmışsa
             *
             * Bu durumda lisans ilk kez aktive ediliyor demektir.
             */
            if (string.IsNullOrEmpty(startStr) ||
                string.IsNullOrEmpty(endStr) ||
                isExpiredInDb)
            {
                DateTime start = DateTime.Now;

                DateTime end = CalculateEndDate(
                    start,
                    (int)lic.durationValue,
                    (string)lic.durationUnit
                );

                await FireBaseService.client.UpdateAsync(
                    $"licenses/key/{key}",
                    new
                    {
                        startDate = start.ToString("dd.MM.yyyy HH:mm"),
                        endDate = end.ToString("dd.MM.yyyy HH:mm"),
                        isExpired = false,
                        isActive = true
                    }
                );

                return LicenseResult.Valid;
            }

            // Mevcut bitiş tarihi varsa süresi dolmuş mu bakılır
            if (DateTime.TryParse(endStr, out DateTime endDate))
            {
                if (DateTime.Now > endDate)
                {
                    // Süresi dolmuş lisans otomatik kapatılır
                    await FireBaseService.client.UpdateAsync(
                        $"licenses/key/{key}",
                        new { isExpired = true, isActive = false }
                    );

                    DeleteLocalLicense();
                    return LicenseResult.Expired;
                }

                return LicenseResult.Valid;
            }

            // Her ihtimale karşı fallback
            return LicenseResult.Passive;
        }

        /*
         * Süre birimine göre bitiş tarihi hesaplar.
         * Firebase'deki durationUnit alanı ile birebir çalışır.
         */
        private static DateTime CalculateEndDate(
            DateTime start,
            int value,
            string unit) => unit switch
            {
                "minutes" => start.AddMinutes(value),
                "hours" => start.AddHours(value),
                "days" => start.AddDays(value),
                "months" => start.AddMonths(value),
                "years" => start.AddYears(value),
                _ => start
            };
    }

    // ValidateAsync sonucu için enum
    public enum LicenseResult
    {
        Valid,
        NotFound,
        Passive,
        Expired,
        HwidMismatch
    }

    // Lokal lisans dosyasında tutulan model
    public class LocalLicense
    {
        public string LicenseKey { get; set; }
        public string HWID { get; set; }
        public string ActivatedAt { get; set; }
    }
}
