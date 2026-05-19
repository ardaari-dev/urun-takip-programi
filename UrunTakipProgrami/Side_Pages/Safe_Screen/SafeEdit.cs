using FireSharp.Response;
using Newtonsoft.Json;

namespace UrunTakipProgrami.Side_Pages.Safe_Screen
{
    public partial class SafeEdit : Form
    {
        public SafeEdit()
        {
            InitializeComponent();
        }

        public SafeScreen safeScreenForm { get; set; } = null!;
        string safeId = null;

        /*/ Load Event /*/
        private async void SafeEdit_Load(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı var mı kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcıya ait tüm kasaları Firebase'den çek
                    FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/safes");

                    // JSON cevabını string olarak al
                    string json = response.Body;

                    // JSON'u Dictionary formatına çevir
                    var safes = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);

                    // Eğer kasalar varsa comboBox'a ekle
                    if (safes != null)
                    {
                        foreach (var item in safes)
                        {
                            safeComboBox.Items.Add(item.Value["Name"]);
                        }
                    }
                }
            }
            catch
            {
                // Herhangi bir hata olursa genel bir hata mesajı göster
                InfoMessages.Error();
            }
        }


        /*/ Click Event /*/
        private async void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı var mı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcı listeden bir kasa seçmemişse uyarı veriliyor
                    if (safeComboBox.SelectedIndex == -1)
                    {
                        MessageBox.Show("İşleme devam etmek için lütfen listeden bir kasa seçimi yapınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    // Yeni kasa adı boşsa uyarı veriliyor
                    else if (string.IsNullOrEmpty(safeNameNewTextBox.Text))
                    {
                        MessageBox.Show("Lütfen yeni kasa için geçerli bir ad giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        // Seçilen kasanın ID'si null değilse Firebase güncellemesi yapılacak
                        if (safeId != null)
                        {
                            // Güncellenecek kasa bilgileri hazırlanıyor
                            var safeUpdate = new
                            {
                                Name = safeNameNewTextBox.Text,
                                Description = descriptionRichTextBox.Text,
                            };

                            // Firebase üzerinde kasa güncellemesi yapılıyor
                            await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/safes/{safeId}", safeUpdate);

                            // Ana ekran listeyi yeniden yükleyerek güncellenmiş veriyi gösteriyor
                            await safeScreenForm.LoadSafeAsync(UserInformation.userId, safeScreenForm.safeListData);

                            // Kullanıcıya bilgi mesajı gösteriliyor
                            InfoMessages.Information();

                            // Bu form kapatılıyor
                            this.Close();
                        }
                        else
                        {
                            // safeId null ise hata mesajı gösteriliyor
                            InfoMessages.Error();
                        }
                    }
                }
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı gösteriliyor
                InfoMessages.Error();
            }
        }


        /*/ SelectedIndexChanged /*/
        private async void safeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı var mı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcının safeleri Firebase üzerinden yükleniyor
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                    if (FireBaseService.data != null)
                    {
                        // Tüm safeler arasında kullanıcı tarafından seçilen kasayı bul
                        foreach (var item in FireBaseService.data)
                        {
                            if (item.Value["Name"].ToString() == safeComboBox.SelectedItem?.ToString())
                            {
                                // Seçilen kasanın adını yeni textBox'a yaz
                                safeNameNewTextBox.Text = item.Value["Name"];

                                // Seçilen kasanın açıklamasını richTextBox'a yaz
                                descriptionRichTextBox.Text = item.Value["Description"];

                                // Seçilen kasanın ID'sini kaydet
                                safeId = item.Key;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı gösteriliyor
                InfoMessages.Error();
            }
        }
    }
}
