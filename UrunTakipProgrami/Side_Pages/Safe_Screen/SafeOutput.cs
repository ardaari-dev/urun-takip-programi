using FireSharp.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace UrunTakipProgrami.Side_Pages.Safe_Screen
{
    public partial class SafeOutput : Form
    {
        public SafeOutput()
        {
            InitializeComponent();
        }
        public SafeScreen safeScreenForm { get; set; } = null!;
        string name = null;
        string description = null;
        string balance = null;
        string safeId = null;

        /*/ Load Event /*/
        private async void SafeOutput_Load(object sender, EventArgs e)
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
                        // Yüklenen her bir kasanın adı combobox'a ekleniyor
                        foreach (var item in FireBaseService.data)
                            safeComboBox.Items.Add(item.Value["Name"]);
                    }
                }
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı gösteriliyor
                InfoMessages.Error();
            }
        }


        /*/ SelectedIndexChanged Event /*/
        private async void safeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kullanıcının internet bağlantısı olup olmadığı kontrol ediliyor
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Firebase üzerinden kullanıcının tüm kasaları yükleniyor
                await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                if (FireBaseService.data != null)
                {
                    // Combobox'tan seçilen kasa adına karşılık gelen kasa ID'si bulunuyor
                    foreach (var item in FireBaseService.data)
                    {
                        if (item.Value["Name"].ToString() == safeComboBox.SelectedItem?.ToString())
                            safeId = item.Key; // Seçilen kasanın ID'si global değişkene atanıyor
                    }
                }
            }
        }


        /*/ Click Event /*/
        private async void saveButton_Click(object sender, EventArgs e)
        {
            // Kullanıcının internet bağlantısı kontrol ediliyor
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Kullanıcı combobox'tan kasa seçmemişse uyarı veriliyor
                if (safeComboBox.SelectedIndex == -1)
                {
                    MessageBox.Show("İşleme devam etmek için lütfen listeden bir kasa seçimi yapınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Kullanıcı çıkış yapmak istediği miktarı girmemişse uyarı veriliyor
                else if (string.IsNullOrEmpty(balanceTextBox.Text))
                {
                    MessageBox.Show("Lütfen yeni kasa için geçerli bir ad giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    // Seçilen kasanın ID'si mevcutsa işleme devam ediliyor
                    if (safeId != null)
                    {
                        try
                        {
                            // Kullanıcının girdiği miktar okunuyor ve TR kültür formatında double'a çevriliyor
                            double current = double.Parse(balanceTextBox.Text, new System.Globalization.CultureInfo("tr-TR"));
                            double oldBalance = 0.00;
                            double newBalance = 0.00;

                            // Seçilen kasanın mevcut bakiyesi Firebase'den çekiliyor
                            FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/safes/{safeId}");
                            dynamic data = JsonConvert.DeserializeObject<dynamic>(response.Body);

                            oldBalance = double.Parse(data.Balance.ToString(), new System.Globalization.CultureInfo("tr-TR"));

                            // Eğer mevcut bakiye girilen miktardan azsa uyarı veriliyor
                            if (oldBalance < current)
                            {
                                MessageBox.Show("Gerekli bakiye yetersiz. Lütfen kasa bakiyesini kontrol ediniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            // Yeni bakiye hesaplanıyor
                            newBalance = oldBalance - current;

                            // Tüm kasalar tekrar yükleniyor (seçilen kasanın adı ve açıklaması alınacak)
                            await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                            foreach (var item in FireBaseService.data)
                            {
                                if (item.Value["Name"].ToString() == safeComboBox.SelectedItem?.ToString())
                                {
                                    name = item.Value["Name"]; // Seçilen kasanın adı
                                    description = item.Value["Description"]; // Seçilen kasanın açıklaması
                                    safeId = item.Key; // Seçilen kasanın ID'si
                                }
                            }

                            // Yeni bakiye ve çıkış miktarı TR kültür formatında string'e çevriliyor
                            string formattedNewBalance = newBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                            string formattedCurrentBalance = current.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                            // Firebase için güncellenen kasa bilgisi
                            var safeUpdate = new
                            {
                                Balance = formattedNewBalance,
                            };

                            // Kasa çıkışı işlemi için transaction verisi oluşturuluyor
                            var safeTransactionAdd = new
                            {
                                Name = name,
                                Balance = formattedCurrentBalance,
                                BalanceDescription = descriptionRichTextBox.Text,
                                Transaction = "Kasa Çıkışı",
                                Time = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss", new System.Globalization.CultureInfo("tr-TR")),
                            };

                            // Transaction ID oluşturuluyor
                            string safeTransactionId = Guid.NewGuid().ToString();

                            // Firebase'de kasa güncelleniyor
                            await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/safes/{safeId}", safeUpdate);

                            // Firebase'e yeni kasa çıkışı transaction kaydediliyor
                            await FireBaseService.client.SetAsync($"users/{UserInformation.userId}/safeTransaction/{safeTransactionId}", safeTransactionAdd);

                            // Kasa ekranı verileri güncelleniyor
                            await safeScreenForm.LoadSafeAsync(UserInformation.userId, safeScreenForm.safeListData);
                            safeScreenForm.LoadSafeTransactionsAsync(UserInformation.userId, safeScreenForm.safeTransactionsData);
                            safeScreenForm.LoadSafeDataAsync();
                            await safeScreenForm.TotalBalanceUpdate();

                            // İşlem başarılı mesajı
                            InfoMessages.Information();

                            // Form kapanıyor
                            this.Close();
                        }
                        catch
                        {
                            // İşlem sırasında bir hata oluşursa uyarı veriliyor
                            InfoMessages.Error();
                        }

                    }
                    else
                    {
                        // Seçilen kasa ID'si yoksa hata mesajı
                        InfoMessages.Error();
                    }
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
