using System.Windows.Forms;
using WinFormTimer = System.Windows.Forms.Timer; // Timer için kısa isim ataması

namespace UrunTakipProgrami
{
    public static class NetworkConnection
    {
        // Windows Forms Timer nesnesi oluşturuyoruz, internet durumunu belirli aralıklarla kontrol edecek.
        private static readonly WinFormTimer networkTimer = new WinFormTimer();

        // Static constructor: sınıf ilk kullanıldığında çalışır ve Timer'ı başlatır.
        static NetworkConnection()
        {
            // Timer'ın her çalışmasının aralığını milisaniye cinsinden ayarlıyoruz (5000ms = 5 saniye)
            networkTimer.Interval = 2000;

            // Timer her çalıştığında Start metodunu tetikleyecek
            networkTimer.Tick += Start;

            // Timer'ı başlatıyoruz; artık her 5 saniyede bir Start metodu çalışacak
            networkTimer.Start();
        }

        // Internete istek atmak için HttpClient nesnesi oluşturuluyor
        private static readonly HttpClient httpClient = new HttpClient()
        {
            // Eğer sunucudan cevap gelmezse en fazla 5 saniye bekle
            Timeout = TimeSpan.FromSeconds(2)
        };

        // Asenkron metod: internet bağlantısının olup olmadığını kontrol ediyor
        public static async Task<bool> IsConnectedAsync()
        {
            try
            {
                // Google'ın bağlantı testi için özel URL'sine istek atıyoruz
                var response = await httpClient.GetAsync("http://clients3.google.com/generate_204");

                // HTTP 204 No Content gelirse internet var demektir
                return response.StatusCode == System.Net.HttpStatusCode.NoContent;
            }
            catch
            {
                // Herhangi bir hata oluşursa internet yok kabul edilir
                return false;
            }
        }

        // Formun aynı anda birden fazla açılmasını engellemek için flag
        private static bool openForm = false;

        // Internet durumunu kontrol eden ve NoNetwork formunu açan metod
        public static async Task checkControl()
        {
            // Önce internet bağlantısını kontrol et
            bool isConnected = await IsConnectedAsync();

            // Eğer internet yoksa ve form zaten açık değilse
            if (!isConnected && !openForm)
            {
                // Form açılıyor, flag true yap
                openForm = true;

                // NoNetwork formunu modal olarak açıyoruz; kullanıcı kapatana kadar kod bekler
                using (NoNetwork noNetwork = new NoNetwork())
                {
                    noNetwork.ShowDialog();
                }

                // Form kapandıktan sonra flag'i false yap, böylece tekrar açılabilir
                openForm = false;
            }
        }

        // Timer her çalıştığında Start metodu çağrılır
        public static async void Start(object sender, EventArgs e)
        {
            // Timer tetiklendiğinde internet kontrolünü yap
            await checkControl();
        }
    }
}
