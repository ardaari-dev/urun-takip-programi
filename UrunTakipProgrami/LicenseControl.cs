using System.Windows.Forms;
using WinFormTimer = System.Windows.Forms.Timer; // Timer için kısa isim ataması

namespace UrunTakipProgrami
{
    public static class LicenseControl
    {
        // Windows Forms Timer nesnesi oluşturuyoruz, internet durumunu belirli aralıklarla kontrol edecek.
        private static readonly WinFormTimer licenseTimer = new WinFormTimer();
        private static bool licensesAlert = false;

        // Static constructor: sınıf ilk kullanıldığında çalışır ve Timer'ı başlatır.
        static LicenseControl()
        {
            // Timer'ın her çalışmasının aralığını milisaniye cinsinden ayarlıyoruz (5000ms = 5 saniye)
            licenseTimer.Interval = 2000;

            // Timer her çalıştığında Start metodunu tetikleyecek
            licenseTimer.Tick += Start;

            // Timer'ı başlatıyoruz; artık her 5 saniyede bir Start metodu çalışacak
            licenseTimer.Start();
        }

        // Lisans durumunu kontrol eden ve LicenseActiveForm formunu açan metod
        public static async Task checkControl()
        {
            var licenseResult = await LicenseManager.ValidateAsync();

            // Eğer lisans yoksa;
            if (licenseResult != LicenseResult.Valid)
            {
                licensesAlert = true;
                MessageBox.Show(
                    "Lisans geçersiz, süresi dolmuş veya başka bir cihazda kullanılıyor.",
                    "Lisans Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Application.Restart();
                return;
            }
        }

        // Timer her çalıştığında Start metodu çağrılır
        public static async void Start(object sender, EventArgs e)
        {
            if (licensesAlert == true)
                return;
            // Timer tetiklendiğinde lisans kontrolünü yap
            await checkControl();
        }
    }
}
