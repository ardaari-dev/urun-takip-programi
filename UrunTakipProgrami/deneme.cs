//using FireSharp.Response;
//using Newtonsoft.Json;
//using System;
//using System.IO;
//using System.Management;
//using System.Threading.Tasks;

//namespace UrunTakipProgrami
//{
//    public static class LicenseManager
//    {
//        public static readonly string LicenseFolder =
//            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "PixelEnvanter");

//        public static readonly string LicenseFile =
//            Path.Combine(LicenseFolder, "license.json");

//        // -----------------------------
//        // LOCAL VAR MI
//        // -----------------------------
//        public static bool HasLocalLicense()
//        {
//            return File.Exists(LicenseFile);
//        }

//        // -----------------------------
//        // LOCAL OKU
//        // -----------------------------
//        public static LocalLicense ReadLocal()
//        {
//            if (!HasLocalLicense())
//                return null;

//            return JsonConvert.DeserializeObject<LocalLicense>(
//                File.ReadAllText(LicenseFile));
//        }

//        // -----------------------------
//        // LOCAL KAYDET
//        // -----------------------------
//        public static void SaveLocal(string licenseKey)
//        {
//            if (!Directory.Exists(LicenseFolder))
//                Directory.CreateDirectory(LicenseFolder);

//            var local = new LocalLicense
//            {
//                LicenseKey = licenseKey,
//                HWID = GetHWID(),
//                ActivatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
//            };

//            File.WriteAllText(
//                LicenseFile,
//                JsonConvert.SerializeObject(local, Formatting.Indented));
//        }

//        // -----------------------------
//        // LOCAL SİL
//        // -----------------------------
//        public static void DeleteLocalLicense()
//        {
//            if (File.Exists(LicenseFile))
//                File.Delete(LicenseFile);
//        }

//        // -----------------------------
//        // HWID
//        // -----------------------------
//        public static string GetHWID()
//        {
//            string cpuId = "";
//            using (var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
//            {
//                foreach (var item in searcher.Get())
//                {
//                    cpuId = item["ProcessorId"].ToString();
//                    break;
//                }
//            }
//            return cpuId.GetHashCode().ToString("X");
//        }

//        // -----------------------------
//        // ANA DOĞRULAMA
//        // -----------------------------
//        public static async Task<LicenseResult> ValidateAsync()
//        {
//            var local = ReadLocal();
//            if (local == null)
//                return LicenseResult.NotFound;

//            var response = await FireBaseService.client.GetAsync($"licenses/{local.LicenseKey}");
//            if (response.Body == "null")
//                return LicenseResult.NotFound;

//            dynamic lic = JsonConvert.DeserializeObject<dynamic>(response.Body);

//            bool isActive = lic.isActive != null && (bool)lic.isActive;
//            if (!isActive)
//                return LicenseResult.Passive;

//            string licenseType = lic.licenseType == null
//                ? ""
//                : lic.licenseType.ToString().ToLower();

//            if (licenseType == "lifetime")
//            {
//                if (lic.hwid == null)
//                {
//                    await FireBaseService.client.UpdateAsync(
//                        $"licenses/{local.LicenseKey}",
//                        new { hwid = local.HWID });
//                    return LicenseResult.Valid;
//                }

//                if (lic.hwid.ToString() != local.HWID)
//                    return LicenseResult.HwidMismatch;

//                return LicenseResult.Valid;
//            }

//            bool hasStart = lic.startDate != null && !string.IsNullOrEmpty(lic.startDate.ToString());
//            bool hasEnd = lic.endDate != null && !string.IsNullOrEmpty(lic.endDate.ToString());

//            if (!hasStart || !hasEnd)
//            {
//                DateTime start = DateTime.Now;
//                DateTime end = CalculateEndDate(
//                    start,
//                    (int)lic.durationValue,
//                    (string)lic.durationUnit);

//                await FireBaseService.client.UpdateAsync(
//                    $"licenses/{local.LicenseKey}",
//                    new
//                    {
//                        startDate = start.ToString("dd.MM.yyyy HH:mm"),
//                        endDate = end.ToString("dd.MM.yyyy HH:mm"),
//                        isExpired = false,
//                        isActive = true,
//                        hwid = local.HWID
//                    });

//                return LicenseResult.Valid;
//            }

//            DateTime endDate = DateTime.Parse(lic.endDate.ToString());

//            if (DateTime.Now > endDate)
//                return LicenseResult.Expired;

//            if (lic.hwid != null && lic.hwid.ToString() != local.HWID)
//                return LicenseResult.HwidMismatch;

//            return LicenseResult.Valid;
//        }


//        // -----------------------------
//        // SÜRESİZ
//        // -----------------------------
//        private static async Task<LicenseResult> ValidateLifetime(dynamic lic, LocalLicense local)
//        {
//            if (lic.hwid == null)
//            {
//                await FireBaseService.client.UpdateAsync(
//                    $"licenses/{local.LicenseKey}",
//                    new { hwid = local.HWID });

//                return LicenseResult.Valid;
//            }

//            if ((string)lic.hwid != local.HWID)
//                return LicenseResult.HwidMismatch;

//            return LicenseResult.Valid;
//        }

//        // -----------------------------
//        // SÜRELİ
//        // -----------------------------
//        private static async Task<LicenseResult> ValidateTimed(dynamic lic, LocalLicense local)
//        {
//            // 🟢 PASİF → AKTİF SONRASI YENİDEN BAŞLAT
//            if (lic.startDate == null || lic.endDate == null || lic.isExpired == true)
//            {
//                DateTime start = DateTime.Now;
//                DateTime end = CalculateEndDate(
//                    start,
//                    (int)lic.durationValue,
//                    (string)lic.durationUnit);

//                await FireBaseService.client.UpdateAsync(
//                    $"licenses/{local.LicenseKey}",
//                    new
//                    {
//                        startDate = start.ToString("dd.MM.yyyy HH:mm"),
//                        endDate = end.ToString("dd.MM.yyyy HH:mm"),
//                        isExpired = false,
//                        isActive = true,
//                        hwid = local.HWID
//                    });

//                return LicenseResult.Valid;
//            }

//            DateTime endDate = DateTime.Parse((string)lic.endDate);

//            // ❌ GERÇEKTEN SÜRESİ BİTMİŞSE
//            if (DateTime.Now > endDate)
//            {
//                await FireBaseService.client.UpdateAsync(
//                    $"licenses/{local.LicenseKey}",
//                    new { isExpired = true, isActive = false });

//                DeleteLocalLicense();
//                return LicenseResult.Expired;
//            }

//            if (lic.hwid != null && (string)lic.hwid != local.HWID)
//                return LicenseResult.HwidMismatch;

//            return LicenseResult.Valid;
//        }

//        private static DateTime CalculateEndDate(DateTime start, int value, string unit)
//        {
//            return unit switch
//            {
//                "minutes" => start.AddMinutes(value),
//                "hours" => start.AddHours(value),
//                "days" => start.AddDays(value),
//                "months" => start.AddMonths(value),
//                "years" => start.AddYears(value),
//                _ => start
//            };
//        }
//    }

//    public enum LicenseResult
//    {
//        Valid,
//        NotFound,
//        Passive,
//        Expired,
//        HwidMismatch
//    }

//    public class LocalLicense
//    {
//        public string LicenseKey { get; set; }
//        public string HWID { get; set; }
//        public string ActivatedAt { get; set; }
//    }
//}
