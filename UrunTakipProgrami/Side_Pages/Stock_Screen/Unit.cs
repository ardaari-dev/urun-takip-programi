using FireSharp.Response;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunTakipProgrami.Side_Pages.Stock_Screen
{
    // Unit sınıfı, ürünlerin birimlerini yönetmek için kullanılan formu temsil eder
    public partial class Unit : Form
    {
        // Form yapıcı metodu
        public Unit()
        {
            InitializeComponent();
        }

        // StockScreen formu, ana ekrandan veri güncellemeleri yapılacak
        public StockScreen stockScreenForm { get; set; } = null!;

        // Birim ID'si, birimleri güncellerken gerekli olacak
        string unitId = null;

        /*/ Form yüklendiğinde çağrılan metod /*/
        private async void Unit_Load(object sender, EventArgs e)
        {
            try
            {
                // Birim verilerini Firebase'den yükle
                await LoadComboBoxData();
            }
            catch
            {
                // Bir hata oluşursa kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }

        /*/ Birim güncelleme combo box'ı seçildiğinde tetiklenen metod /*/
        private async void unitUpdateComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısını kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Firebase'den birimler verilerini yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/units");

                    if (FireBaseService.data != null)
                    {
                        // Seçilen birimin ID'sini bul
                        foreach (var item in FireBaseService.data)
                        {
                            if (item.Value["Name"].ToString() == unitUpdateComboBox.SelectedItem?.ToString())
                                unitId = item.Key;
                        }
                    }
                }
            }
            catch
            {
                // Bir hata oluşursa kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }

        /*/ Birim güncelleme butonuna tıklanıldığında çalışan metod /*/
        private async void saveUpdateButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısını kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcı birim seçmemişse uyarı göster
                    if (unitUpdateComboBox.SelectedIndex == -1)
                    {
                        MessageBox.Show("İşleme devam etmek için lütfen listeden bir birim seçimi yapınız.",
                                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    // Yeni birim adı boşsa uyarı göster
                    else if (string.IsNullOrEmpty(unitNameNewTextBox.Text))
                    {
                        MessageBox.Show("Lütfen yeni birim için geçerli bir ad giriniz.",
                                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        // Eğer unitId mevcutsa Firebase'deki veriyi güncelle
                        if (unitId != null)
                        {
                            var unitUpdate = new
                            {
                                Name = unitNameNewTextBox.Text,
                            };

                            await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/units/{unitId}", unitUpdate);
                            // ComboBox'ları tekrar yükle
                            await LoadComboBoxData();
                            // Stok ekranını güncelle
                            await stockScreenForm.LoadListDataUnit();
                            unitNameNewTextBox.Clear();
                            // Başarı mesajı göster
                            InfoMessages.Information();
                        }
                        else
                        {
                            // unitId boşsa hata mesajı göster
                            InfoMessages.Error();
                        }
                    }
                }
            }
            catch
            {
                // Hata oluşursa kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }

        /*/ Birim ekleme butonuna tıklanıldığında çalışan metod /*/
        private async void saveAddButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısını kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Birim adı boşsa uyarı göster
                    if (!string.IsNullOrEmpty(unitNameTextBox.Text))
                    {
                        try
                        {
                            // Yeni bir birim ID'si oluştur
                            string unitId = Guid.NewGuid().ToString();
                            var unitData = new
                            {
                                Name = unitNameTextBox.Text,
                            };

                            // Firebase'e ekleme işlemi
                            string path = $"users/{UserInformation.userId}/units/{unitId}";
                            await FireBaseService.client.SetAsync(path, unitData);

                            // ComboBox'ları tekrar yükle
                            await LoadComboBoxData();
                            // Stok ekranını güncelle
                            await stockScreenForm.LoadListDataUnit();
                            unitNameTextBox.Clear();
                            // Başarı mesajı göster
                            InfoMessages.Information();
                        }
                        catch
                        {
                            // Hata oluşursa kullanıcıya hata mesajı göster
                            InfoMessages.Error();
                        }
                    }
                    else
                    {
                        // Birim adı boş bırakılmışsa uyarı göster
                        MessageBox.Show("Birim adı alanı boş bırakılamaz. Lütfen bir ad giriniz.",
                                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            catch
            {
                // Hata oluşursa kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }

        /*/ Birim silme butonuna tıklanıldığında çalışan metod /*/
        private async void saveDeleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısını kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcı birim seçmemişse uyarı göster
                    if (unitDeleteComboBox.SelectedIndex == -1)
                    {
                        MessageBox.Show("Bu işlem için bir birim seçimi zorunludur.",
                                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        string unitDeleteId = null;

                        // Firebase'den mevcut birimleri yükle
                        await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/units");

                        if (FireBaseService.data != null)
                        {
                            // Seçilen birimin ID'sini bul
                            foreach (var item in FireBaseService.data)
                            {
                                if (item.Value["Name"].ToString() == unitDeleteComboBox.SelectedItem?.ToString())
                                    unitDeleteId = item.Key;
                            }
                        }

                        // Eğer birim ID'si bulunursa silme işlemi yapılır
                        if (unitDeleteId != null)
                        {
                            DialogResult result = MessageBox.Show("Seçili kaydı kalıcı olarak silmek istediğinizden emin misiniz?",
                                                                  "İşlem Bekleniyor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (result == DialogResult.Yes)
                            {
                                // Firebase'den birimi sil
                                await FireBaseService.client.DeleteAsync($"users/{UserInformation.userId}/units/{unitDeleteId}");
                                // ComboBox'ları tekrar yükle
                                await LoadComboBoxData();
                                // Stok ekranını güncelle
                                await stockScreenForm.LoadListDataUnit();
                                // Başarı mesajı göster
                                InfoMessages.Information();
                            }
                        }
                        else
                        {
                            // Birim bulunamadıysa hata mesajı göster
                            InfoMessages.Error();
                        }
                    }
                }
            }
            catch
            {
                // Hata oluşursa kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }

        /*/ Firebase'den birim verilerini yükleyip ComboBox'lara eklemek için kullanılan metod /*/
        public async Task LoadComboBoxData()
        {
            try
            {
                // İnternet bağlantısını kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // ComboBox'lardaki mevcut verileri temizle
                    unitDeleteComboBox.Items.Clear();
                    unitUpdateComboBox.Items.Clear();

                    // Firebase'den birimleri yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/units");

                    if (FireBaseService.data != null)
                    {
                        // Firebase'den alınan verileri ComboBox'lara ekle
                        foreach (var item in FireBaseService.data)
                        {
                            unitDeleteComboBox.Items.Add(item.Value["Name"]);
                            unitUpdateComboBox.Items.Add(item.Value["Name"]);
                        }
                    }
                }
            }
            catch
            {
                // Hata oluşursa kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }
    }
}
