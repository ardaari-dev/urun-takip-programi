using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using Newtonsoft.Json;
using System.Text;

namespace UrunTakipProgrami
{
    // Firebase ile veri çekme/gönderme işlemlerini yöneten statik servis sınıfı
    public static class FireBaseService
    {
        // Firebase API anahtarı (kimlik doğrulama için)
        public static string apiKey = "AIzaSyA5DPbjqn_VoXi6iC-nIQ0AdbP1wz4r8vY";

        // Firebase veritabanı URL'si
        public static readonly string dbUrl = "https://pixelenvanter-e2998-default-rtdb.firebaseio.com/";

        // Firebase yapılandırması: AuthSecret ve veritabanı yolu
        public static IFirebaseConfig config = new FirebaseConfig
        {
            AuthSecret = "OhftsQlAkQiuw15OBgwerwI9SlHQpaDcEd9wFHeV",
            BasePath = dbUrl
        };

        // Firebase istemcisi (veri çekme/güncelleme için)
        public static IFirebaseClient client = new FireSharp.FirebaseClient(config);

        // Firebase'den çekilen verileri saklamak için global değişken
        public static dynamic data = null!;

        // Belirtilen URL'den veriyi async olarak çek ve 'data' değişkenine yükle
        public static async Task LoadDataAsync(string url)
        {
            // İnternet bağlantısı var mı kontrol et
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Firebase'den veri çek
                FirebaseResponse response = await FireBaseService.client.GetAsync(url);

                // JSON verisini Dictionary olarak deserialize et
                data = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(response.Body);
            }
        }

        // Firebase Auth kullanarak şifre sıfırlama e-postası gönder
        public static async Task SendPasswordResetEmail(string email)
        {
            using (var client = new HttpClient())
            {
                // POST isteği için payload oluştur
                var payload = new
                {
                    requestType = "PASSWORD_RESET",
                    email = email
                };

                // Payload'u JSON formatına çevir ve HttpContent oluştur
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                // Firebase Auth endpoint'ine POST isteği gönder
                var response = await client.PostAsync($"https://identitytoolkit.googleapis.com/v1/accounts:sendOobCode?key={apiKey}", content);
                string responseBody = await response.Content.ReadAsStringAsync();

                // Başarılı ise kullanıcıya bilgi mesajı göster, değilse hata mesajı
                if (response.IsSuccessStatusCode)
                    MessageBox.Show("Şifre sıfırlama linki e-posta adresinize gönderildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    InfoMessages.Error();
            }
        }
    }
}
