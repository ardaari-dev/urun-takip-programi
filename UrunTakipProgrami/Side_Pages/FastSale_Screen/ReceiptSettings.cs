using FireSharp.Response;
using Newtonsoft.Json;

namespace UrunTakipProgrami.Side_Pages.FastSale_Screen
{
    public partial class ReceiptSettings : Form
    {
        public ReceiptSettings()
        {
            InitializeComponent();
        }

        /*/ Click Event /*/
        private async void saveCompanyNameButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcının mevcut "receiptSettings" verilerini Firebase'den çek
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/receiptSettings");

                    // TextBox'tan firma adını al ve boşlukları temizle
                    string companyName = companyNameTextBox.Text.Trim();

                    // Eğer veri yoksa (yeni kayıt)
                    if (FireBaseService.data == null || FireBaseService.data?.Count == 0)
                    {
                        try
                        {
                            // Yeni bir ID oluştur
                            string companyNameId = Guid.NewGuid().ToString();

                            // Firma adı boşsa varsayılan ad ata
                            if (string.IsNullOrEmpty(companyName))
                                companyName = "CompanyName";

                            if (companyName != null)
                            {
                                var companyData = new
                                {
                                    Name = companyName,
                                };

                                string path = $"users/{UserInformation.userId}/receiptSettings/{companyNameId}";

                                // Firebase’e yeni veriyi kaydet
                                await FireBaseService.client.SetAsync(path, companyData);

                                InfoMessages.Information(); // Başarı mesajı
                            }
                            else
                            {
                                InfoMessages.Error();
                                return;
                            }
                        }
                        catch
                        {
                            InfoMessages.Error(); // Hata durumunda
                        }
                    }
                    else // Veri zaten varsa (güncelleme)
                    {
                        try
                        {
                            string companyNameId = null;

                            // Mevcut kaydın ID’sini al
                            foreach (var item in FireBaseService.data)
                                companyNameId = item.Key;

                            if (companyNameId != null)
                            {
                                if (string.IsNullOrEmpty(companyName))
                                    companyName = "CompanyName";

                                if (companyName != null)
                                {
                                    var companyData = new
                                    {
                                        Name = companyName,
                                    };

                                    string path = $"users/{UserInformation.userId}/receiptSettings/{companyNameId}";

                                    // Firebase’de mevcut veriyi güncelle
                                    await FireBaseService.client.UpdateAsync(path, companyData);

                                    InfoMessages.Information(); // Başarı mesajı
                                }
                                else
                                {
                                    InfoMessages.Error();
                                    return;
                                }
                            }
                            else
                            {
                                InfoMessages.Error(); // ID bulunamazsa hata
                                return;
                            }
                        }
                        catch
                        {
                            InfoMessages.Error();
                        }
                    }
                }
            }
            catch
            {
                InfoMessages.Error(); // Genel hata
            }
        }

        private async Task<dynamic> GetCompanyDataAsync()
        {
            try
            {
                // İnternet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Firebase'den veriler çekiliyor
                    FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/receiptSettings");

                    // Eğer veri null değilse JSON parse edilerek dinamik nesne olarak döndürülüyor
                    if (response.Body != "null")
                        return JsonConvert.DeserializeObject<dynamic>(response.Body);
                }
            }
            catch
            {
                // Hata durumunda kullanıcı bilgilendiriliyor
                InfoMessages.Error("Firma verileri alınamadı.");
            }

            // Eğer veri alınamazsa null döndürülüyor
            return null;
        }


        /*/ Load Event /*/
        private async void ReceiptSettings_Load(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    string companyNameId = null;

                    var companyData = await GetCompanyDataAsync();

                    // Null Kontrolü (Önceki hatayı çözmüştük)
                    if (companyData != null)
                    {
                        // Firebase’den gelen veriler üzerinden dön
                        foreach (var item in companyData)
                        {
                            // 🌟 DÜZELTME 1: item.Key yerine item.Name kullanıldı (JProperty'nin anahtarı)
                            companyNameId = item.Name;

                            // TextBox’a firma adını yaz
                            // 🌟 DÜZELTME 2: item.Value, asıl şirket nesnesidir. 
                            // Name özelliğine buradan erişiyoruz.
                            if (item.Value != null)
                            {
                                companyNameTextBox.Text = item.Value.Name.ToString();

                                // NOT: Eğer sadece ilk kaydı istiyorsanız döngüyü burada bitirin.
                                break;
                            }

                            
                        }
                    }
                }
                if (string.IsNullOrEmpty(companyNameTextBox.Text))
                    companyNameTextBox.Text = "CompanyName";
            }
            catch
            {
                // InfoMessages.Error(); // Hata durumunda mesaj göster
                InfoMessages.Error();
            }
        }
    }
}
