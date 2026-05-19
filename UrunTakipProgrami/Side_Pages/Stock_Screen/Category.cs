using FireSharp.Response; // Firebase’den dönen yanıtları almak için gerekli
using Newtonsoft.Json; // JSON verilerini parse ve serialize etmek için kullanılır
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // Windows Form uygulamaları için gerekli

namespace UrunTakipProgrami.Side_Pages.Stock_Screen
{
    public partial class Category : Form
    {
        public Category()
        {
            InitializeComponent(); // Formdaki tüm UI bileşenlerini başlatır (textbox, combobox, button vb.)
        }

        // Ana stok ekranına erişmek için referans tutulur
        public StockScreen stockScreenForm { get; set; } = null;

        // Güncelleme işlemi sırasında seçilen kategorinin Firebase ID'si burada saklanır
        string categoryId = null;

        /*/ SelectedIndexChanged Event: categoryUpdateComboBox’tan seçim yapıldığında tetiklenir /*/
        private async void categoryUpdateComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // İnternet bağlantısını kontrol eder
            bool isConnected = await NetworkConnection.IsConnectedAsync();

            if (isConnected)
            {
                // Firebase’den kullanıcıya ait kategorileri al
                FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/categories");
                string json = response.Body; // JSON verisini string olarak al
                var data = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json); // JSON’u Dictionary’e çevir

                if (data != null)
                {
                    // Seçilen combobox öğesinin ID’sini bul
                    foreach (var item in data)
                    {
                        if (item.Value["Name"].ToString() == categoryUpdateComboBox.SelectedItem.ToString())
                        {
                            categoryId = item.Key; // ID burada saklanır
                        }
                    }
                }
            }
        }

        /*/ Click Event: Kategori güncelleme /*/
        private async void saveUpdateButton_Click(object sender, EventArgs e)
        {
            if (categoryUpdateComboBox.SelectedIndex == -1)
            {
                // Hiç kategori seçilmemişse uyarı mesajı göster
                MessageBox.Show("İşleme devam etmek için lütfen listeden bir kategori seçimi yapınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (string.IsNullOrEmpty(categoryNameNewTextBox.Text))
            {
                // Yeni kategori adı boşsa uyarı mesajı
                MessageBox.Show("Lütfen yeni kategori için geçerli bir ad giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    if (categoryId != null)
                    {
                        // Güncellenecek veri objesi
                        var safeUpdate = new
                        {
                            Name = categoryNameNewTextBox.Text,
                        };

                        // Firebase’de kategori bilgisini güncelle
                        await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/categories/{categoryId}", safeUpdate);

                        // ComboBox’ları ve stok ekranını güncelle
                        await LoadComboBoxData();
                        await stockScreenForm.LoadListDataCategory();

                        // Textbox temizle
                        categoryNameNewTextBox.Clear();

                        InfoMessages.Information(); // Başarılı işlem mesajı
                    }
                    else
                    {
                        InfoMessages.Error(); // ID bulunamazsa hata mesajı
                    }
                }
            }
        }

        /*/ Click Event: Kategori ekleme /*/
        private async void saveAddButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(categoryNameTextBox.Text))
            {
                try
                {
                    bool isConnected = await NetworkConnection.IsConnectedAsync();
                    if (isConnected)
                    {
                        string categoryId = Guid.NewGuid().ToString(); // Yeni kategori için benzersiz ID
                        var categoryData = new
                        {
                            Name = categoryNameTextBox.Text, // Kategori adı
                        };
                        string path = $"users/{UserInformation.userId}/categories/{categoryId}"; // Firebase path

                        // Firebase’e kaydet
                        await FireBaseService.client.SetAsync(path, categoryData);

                        // ComboBox ve stok ekranını güncelle
                        await LoadComboBoxData();
                        await stockScreenForm.LoadListDataCategory();

                        // Textbox temizle
                        categoryNameTextBox.Clear();
                        InfoMessages.Information(); // Başarılı mesaj
                    }
                }
                catch
                {
                    InfoMessages.Error(); // Hata mesajı
                }
            }
            else
            {
                // Textbox boşsa kullanıcı uyarısı
                MessageBox.Show("Kategori adı alanı boş bırakılamaz. Lütfen bir ad giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        /*/ Click Event: Kategori silme /*/
        private async void saveDeleteButton_Click(object sender, EventArgs e)
        {
            if (categoryDeleteComboBox.SelectedIndex == -1)
            {
                // Hiç kategori seçilmemişse uyarı mesajı
                MessageBox.Show("Bu işlem için bir kategori seçimi zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    string categoryDeleteId = null;

                    // Firebase’den kategorileri al
                    FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/categories");
                    string json = response.Body;
                    var safes = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);

                    if (safes != null)
                    {
                        // Seçilen kategorinin ID’sini bul
                        foreach (var item in safes)
                        {
                            if (item.Value["Name"].ToString() == categoryDeleteComboBox.SelectedItem.ToString())
                            {
                                categoryDeleteId = item.Key;
                            }
                        }
                    }
                    if (categoryDeleteId != null)
                    {
                        // Kullanıcı onayı al
                        DialogResult result = MessageBox.Show("Seçili kaydı kalıcı olarak silmek istediğinizden emin misiniz?", "İşlem Bekleniyor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            // Firebase’den sil
                            await FireBaseService.client.DeleteAsync($"users/{UserInformation.userId}/categories/{categoryDeleteId}");

                            // ComboBox ve stok ekranını güncelle
                            await LoadComboBoxData();
                            await stockScreenForm.LoadListDataCategory();
                            InfoMessages.Information(); // Başarı mesajı

                            categoryDeleteId = null; // ID temizle
                        }
                        else
                            return;
                    }
                    else
                    {
                        InfoMessages.Error(); // ID bulunamazsa hata mesajı
                    }
                }
            }
        }

        /*/ Form Load Event: Form açıldığında ComboBox’ları yükler /*/
        private async void Category_Load(object sender, EventArgs e)
        {
            await LoadComboBoxData(); // ComboBox verilerini yükle
        }

        /*/ Method: ComboBox verilerini Firebase’den çek ve doldur /*/
        public async Task LoadComboBoxData()
        {
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Önce eski verileri temizle
                categoryDeleteComboBox.Items.Clear();
                categoryUpdateComboBox.Items.Clear();

                // Firebase’den kategorileri al
                FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/categories");
                string json = response.Body;
                var safes = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);

                if (safes != null)
                {
                    // ComboBox’ları doldur
                    foreach (var item in safes)
                    {
                        categoryDeleteComboBox.Items.Add(item.Value["Name"]);
                        categoryUpdateComboBox.Items.Add(item.Value["Name"]);
                    }
                }
            }
        }
    }
}
