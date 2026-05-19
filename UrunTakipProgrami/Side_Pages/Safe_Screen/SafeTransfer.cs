using FireSharp.Response;
using Newtonsoft.Json;

namespace UrunTakipProgrami.Side_Pages.Safe_Screen
{
    public partial class SafeTransfer : Form
    {
        public SafeTransfer()
        {
            InitializeComponent();
        }
        public SafeScreen safeScreenForm { get; set; } = null!;
        string firstSafeId = null;
        string secondSafeId = null;
        string name = null;
        string description = null;
        string balance = null;

        /*/ Load Event /*/
        private async void SafeTransfer_Load(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcının tüm kasaları Firebase'den yükleniyor
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                    if (FireBaseService.data != null)
                    {
                        // Yüklenen kasalar combobox'lara ekleniyor
                        foreach (var item in FireBaseService.data)
                        {
                            safeComboBox.Items.Add(item.Value["Name"]); // Gönderen kasa seçimi için
                            safe_Transfer_ComboBox.Items.Add(item.Value["Name"]); // Alıcı kasa seçimi için
                        }
                    }
                }
            }
            catch
            {
                // İşlem sırasında bir hata olursa kullanıcıya hata mesajı gösteriliyor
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
                    // Kullanıcının tüm kasaları Firebase'den yükleniyor
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                    if (FireBaseService.data != null)
                    {
                        // Seçilen kasa adı ile eşleşen kasa ID'si bulunuyor
                        foreach (var item in FireBaseService.data)
                        {
                            if (item.Value["Name"].ToString() == safeComboBox.SelectedItem?.ToString())
                                firstSafeId = item.Key; // Seçilen kasanın ID'si değişkene atanıyor
                        }
                    }
                }
            }
            catch
            {
                // İşlem sırasında hata olursa kullanıcıya hata mesajı gösteriliyor
                InfoMessages.Error();
            }
        }

        private async void safe_Transfer_ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // İnternet bağlantısı kontrol ediliyor
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Kullanıcının tüm kasaları Firebase'den yükleniyor
                await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                if (FireBaseService.data != null)
                {
                    // Seçilen alıcı kasa adı ile eşleşen kasa ID'si bulunuyor
                    foreach (var item in FireBaseService.data)
                    {
                        if (item.Value["Name"].ToString() == safe_Transfer_ComboBox.SelectedItem?.ToString())
                            secondSafeId = item.Key; // Seçilen alıcı kasanın ID'si değişkene atanıyor
                    }
                }
            }
        }


        /*/ Click Event /*/
        private async void saveButton_Click(object sender, EventArgs e)
        {
            // İnternet bağlantısı kontrolü
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Gönderen ve alıcı kasa seçimi kontrolü
                if (safeComboBox.SelectedIndex == -1 || safe_Transfer_ComboBox.SelectedIndex == -1)
                {
                    MessageBox.Show("Transfer işlemi için Gönderen ve Alan kasaları seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Transfer tutarının boş olup olmadığı kontrolü
                else if (string.IsNullOrEmpty(balanceTextBox.Text))
                {
                    MessageBox.Show("Transfer edilecek tutar alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Transfer tutarının sayısal ve geçerli formatta olup olmadığını kontrol et
                if (!decimal.TryParse(balanceTextBox.Text, System.Globalization.NumberStyles.Number, new System.Globalization.CultureInfo("tr-TR"), out decimal transferAmount))
                {
                    MessageBox.Show("Lütfen transfer tutarını doğru ve sayısal bir formatta giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Transfer tutarının sıfırdan büyük olup olmadığı kontrolü
                if (transferAmount <= 0)
                {
                    MessageBox.Show("Transfer tutarı sıfırdan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Gönderen ve alıcı kasaların aynı olup olmadığını kontrol et
                if (safeComboBox.SelectedItem?.ToString() == safe_Transfer_ComboBox.SelectedItem?.ToString())
                {
                    MessageBox.Show("Gönderen ve Alan kasalar aynı olamaz. Lütfen farklı kasalar seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    // Tüm kasaları Firebase’den al
                    FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/safes");
                    string json = response.Body;
                    var safes = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);

                    // Gönderen ve alıcı kasaların bilgilerini tutacak değişkenler
                    string senderId = null, receiverId = null;
                    decimal senderBalance = 0, receiverBalance = 0;
                    string senderName = "", receiverName = "", senderDescription = "", receiverDescription = "";

                    // Kasaları dolaşarak seçilen kasaları bul
                    foreach (var item in safes)
                    {
                        if (item.Value["Name"].ToString() == safeComboBox.SelectedItem?.ToString())
                        {
                            senderId = item.Key;
                            senderName = item.Value["Name"];
                            senderDescription = item.Value["Description"];
                            senderBalance = decimal.Parse(item.Value["Balance"].ToString(), new System.Globalization.CultureInfo("tr-TR"));
                        }

                        if (item.Value["Name"].ToString() == safe_Transfer_ComboBox.SelectedItem?.ToString())
                        {
                            receiverId = item.Key;
                            receiverName = item.Value["Name"];
                            receiverDescription = item.Value["Description"];
                            receiverBalance = decimal.Parse(item.Value["Balance"].ToString(), new System.Globalization.CultureInfo("tr-TR"));
                        }
                    }

                    // Kasaların bulunup bulunmadığını kontrol et
                    if (senderId == null || receiverId == null)
                    {
                        MessageBox.Show("Kasa bilgileri sisteme yüklenemedi. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Gönderen kasadaki bakiye yeterli mi kontrolü
                    if (senderBalance < transferAmount)
                    {
                        MessageBox.Show("İşlem başarısız: Gönderen kasada transfer için yeterli bakiye bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Yeni bakiye hesaplamaları
                    decimal newSenderBalance = senderBalance - transferAmount;
                    decimal newReceiverBalance = receiverBalance + transferAmount;

                    // Bakiye ve tutar formatlama
                    string formattedSenderBalance = newSenderBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                    string formattedReceiverBalance = newReceiverBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                    string formattedTransferAmount = transferAmount.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                    // Gönderen kasanın güncellenmesi
                    await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/safes/{senderId}", new
                    {
                        Name = senderName,
                        Description = senderDescription,
                        Balance = formattedSenderBalance
                    });

                    // Alıcı kasanın güncellenmesi
                    await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/safes/{receiverId}", new
                    {
                        Name = receiverName,
                        Description = receiverDescription,
                        Balance = formattedReceiverBalance
                    });

                    // İşlem zamanı ve ID oluşturulması
                    string time = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss", new System.Globalization.CultureInfo("tr-TR"));
                    string transactionId1 = Guid.NewGuid().ToString();
                    string transactionId2 = Guid.NewGuid().ToString();

                    // Gönderen işlem kaydı
                    var senderTransaction = new
                    {
                        Name = senderName,
                        Balance = formattedTransferAmount,
                        BalanceDescription = $"{receiverName} kasasına transfer. " + descriptionRichTextBox.Text,
                        Transaction = "Kasa Çıkışı",
                        Time = time
                    };

                    // Alıcı işlem kaydı
                    var receiverTransaction = new
                    {
                        Name = receiverName,
                        Balance = formattedTransferAmount,
                        BalanceDescription = $"{senderName} kasasından transfer alındı. " + descriptionRichTextBox.Text,
                        Transaction = "Kasa Girişi",
                        Time = time
                    };

                    // Firebase’e transfer kayıtlarının eklenmesi
                    await FireBaseService.client.SetAsync($"users/{UserInformation.userId}/safeTransaction/{transactionId1}", senderTransaction);
                    await FireBaseService.client.SetAsync($"users/{UserInformation.userId}/safeTransaction/{transactionId2}", receiverTransaction);

                    // Ekranın güncellenmesi
                    await safeScreenForm.LoadSafeAsync(UserInformation.userId, safeScreenForm.safeListData);
                    safeScreenForm.LoadSafeTransactionsAsync(UserInformation.userId, safeScreenForm.safeTransactionsData);
                    safeScreenForm.LoadSafeDataAsync();
                    await safeScreenForm.TotalBalanceUpdate();

                    // Bilgilendirme ve pencerenin kapanması
                    InfoMessages.Information();
                    this.Close();
                }
                catch (Exception ex)
                {
                    // Hata mesajı
                    InfoMessages.Error(ex.Message);
                }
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
