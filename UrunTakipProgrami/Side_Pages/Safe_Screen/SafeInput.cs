using FireSharp.Response;
using Newtonsoft.Json;

namespace UrunTakipProgrami.Side_Pages.Safe_Screen
{
    public partial class SafeInput : Form
    {
        public SafeInput()
        {
            InitializeComponent();
        }

        public SafeScreen safeScreenForm { get; set; } = null!;
        string safeId = null;
        string name = null;
        string description = null;
        string balance = null;

        /*/ Load Event /*/
        private async void SafeInput_Load(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı var mı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcının tüm kasaları Firebase üzerinden yükleniyor
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                    // Eğer veri varsa, combobox'a kasaların isimleri ekleniyor
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            safeComboBox.Items.Add(item.Value["Name"]);
                        }
                    }
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya mesaj gösteriliyor
                InfoMessages.Error();
            }
        }


        /*/ Click Event /*/
        private async void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Eğer kullanıcı combobox'tan kasa seçmemişse uyarı veriliyor
                    if (safeComboBox.SelectedIndex == -1)
                    {
                        MessageBox.Show("İşleme devam etmek için lütfen listeden bir kasa seçimi yapınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    // Eğer kullanıcı bakiye alanını boş bırakmışsa uyarı veriliyor
                    else if (string.IsNullOrEmpty(balanceTextBox.Text))
                    {
                        MessageBox.Show("Lütfen yeni kasa için geçerli bir bakiye giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        // Kasa seçilmiş ve bakiye girilmişse işleme devam
                        if (safeId != null)
                        {
                            // Girilen bakiyeyi double olarak alıyoruz
                            double current = double.Parse(
                                balanceTextBox.Text,
                                System.Globalization.CultureInfo.GetCultureInfo("tr-TR")
                            );

                            double oldBalance = 0.00;
                            double newBalance = 0.00;

                            // Seçilen kasanın mevcut verisini Firebase'den çekiyoruz
                            FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/safes/{safeId}");
                            dynamic data = JsonConvert.DeserializeObject<dynamic>(response.Body);

                            // Mevcut bakiyeyi alıyoruz
                            oldBalance = double.Parse(
                                data.Balance.ToString(),
                                System.Globalization.CultureInfo.GetCultureInfo("tr-TR")
                            );

                            // Yeni bakiye = eski bakiye + girilen bakiye
                            newBalance = oldBalance + current;

                            // Firebase'den tüm kasaları tekrar yükleyip seçilen kasanın diğer bilgilerini alıyoruz
                            await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                            string name = string.Empty;
                            string description = string.Empty;

                            foreach (var item in FireBaseService.data)
                            {
                                if (item.Value["Name"].ToString() == safeComboBox.SelectedItem?.ToString())
                                {
                                    name = item.Value["Name"];
                                    description = item.Value["Description"];
                                    safeId = item.Key;
                                }
                            }

                            // Yeni bakiye ve girilen bakiye için formatlama yapıyoruz
                            string formattedNewBalance = newBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                            string formattedCurrentBalance = current.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                            // Kasanın bakiyesi güncelleniyor
                            var safeUpdate = new
                            {
                                Balance = formattedNewBalance,
                            };

                            // İşlem kaydı oluşturuluyor
                            var safeTransactionAdd = new
                            {
                                Name = name,
                                Balance = formattedCurrentBalance,
                                BalanceDescription = descriptionRichTextBox.Text,
                                Transaction = "Kasa Girişi",
                                Time = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss", new System.Globalization.CultureInfo("tr-TR")),
                            };

                            // İşlem kaydını Firebase'e yazmak için ID oluşturuluyor
                            string safeTransactionId = Guid.NewGuid().ToString();

                            // Firebase'e güncellemeler gönderiliyor
                            await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/safes/{safeId}", safeUpdate);
                            await FireBaseService.client.SetAsync($"users/{UserInformation.userId}/safeTransaction/{safeTransactionId}", safeTransactionAdd);

                            // Ana SafeScreen formunu güncelliyoruz
                            await safeScreenForm.LoadSafeAsync(UserInformation.userId, safeScreenForm.safeListData);
                            await safeScreenForm.TotalBalanceUpdate();
                            safeScreenForm.LoadSafeTransactionsAsync(UserInformation.userId, safeScreenForm.safeTransactionsData);
                            safeScreenForm.LoadSafeDataAsync();

                            // İşlem başarılıysa bilgi mesajı gösteriliyor ve form kapanıyor
                            InfoMessages.Information();
                            this.Close();
                        }
                        else
                        {
                            // safeId null ise hata mesajı
                            InfoMessages.Error();
                        }
                    }
                }
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya bilgi veriliyor
                InfoMessages.Error();
            }
        }


        /*/ SelectedIndexChanged Event /*/
        private async void safeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcının sahip olduğu kasaları Firebase'den yüklüyoruz
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                    if (FireBaseService.data != null)
                    {
                        // Yüklenen kasalar arasında combobox'ta seçilen kasa ile eşleşen kasayı buluyoruz
                        foreach (var item in FireBaseService.data)
                        {
                            if (item.Value["Name"].ToString() == safeComboBox.SelectedItem?.ToString())
                                // Seçilen kasanın ID'si safeId değişkenine atanıyor
                                safeId = item.Key;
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


        /*/ KeyPress Event /*/
        private void balanceTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Delete)
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == ',')
            {
                if (balanceTextBox.Text.Contains(','))
                {
                    e.Handled = true;
                    return;
                }
                return;
            }

            e.Handled = true;
        }
    }
}
