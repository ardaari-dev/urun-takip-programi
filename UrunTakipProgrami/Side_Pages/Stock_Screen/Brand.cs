namespace UrunTakipProgrami.Side_Pages.Stock_Screen
{
    public partial class Brand : Form
    {
        public Brand()
        {
            InitializeComponent(); // Formun tasarım bileşenlerini initialize eder (textbox, combobox vb.).
        }

        // Ana stok ekranına erişmek için referans tutulur.
        public StockScreen stockScreenForm { get; set; } = null!;

        // Güncelleme işlemi sırasında seçilen markanın Firebase ID'si burada saklanır.
        string brandId = null;

        /*/ SelectedIndexChanged Event: brandUpdateComboBox'tan seçim yapıldığında tetiklenir /*/
        private async void brandUpdateComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısını kontrol eder
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Firebase’den kullanıcıya ait markaları yükler
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/brands");

                    if (FireBaseService.data != null)
                    {
                        // Yüklenen veriler arasında, seçilen combobox elemanının ID’sini bulur
                        foreach (var item in FireBaseService.data)
                        {
                            if (item.Value["Name"].ToString() == brandUpdateComboBox.SelectedItem?.ToString())
                                brandId = item.Key; // Seçilen markanın ID'si saklanır
                        }
                    }
                }
            }
            catch
            {
                InfoMessages.Error(); // Hata olursa kullanıcıya mesaj göster
            }
        }

        /*/ Click Event: Yeni marka ekleme /*/
        private async void saveAddButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(brandNameTextBox.Text)) // Textbox boş değilse
            {
                try
                {
                    // İnternet bağlantısı kontrolü
                    bool isConnected = await NetworkConnection.IsConnectedAsync();
                    if (isConnected)
                    {
                        string brandId = Guid.NewGuid().ToString(); // Yeni brand için benzersiz ID oluştur
                        var brandData = new
                        {
                            Name = brandNameTextBox.Text, // Marka adı alınır
                        };

                        string path = $"users/{UserInformation.userId}/brands/{brandId}"; // Firebase path belirlenir

                        // Firebase’e marka bilgilerini kaydeder
                        await FireBaseService.client.SetAsync(path, brandData);

                        // ComboBox’ları günceller
                        await LoadComboBoxData();

                        // Stok ekranındaki marka listesini günceller
                        await stockScreenForm.LoadListDataBrand();

                        // Textbox içeriğini temizler
                        brandNameTextBox.Clear();
                        InfoMessages.Information(); // İşlem başarılı mesajı göster
                    }
                }
                catch
                {
                    InfoMessages.Error(); // Hata durumunda mesaj göster
                }
            }
            else
            {
                // Eğer textbox boşsa kullanıcıya uyarı göster
                MessageBox.Show("Marka adı alanı boş bırakılamaz. Lütfen bir ad giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        /*/ Click Event: Marka güncelleme /*/
        private async void saveUpdateButton_Click(object sender, EventArgs e)
        {
            try
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync(); // İnternet var mı kontrolü
                if (isConnected)
                {
                    if (brandUpdateComboBox.SelectedIndex == -1) // Seçim yapılmamışsa uyar
                    {
                        MessageBox.Show("İşleme devam etmek için lütfen listeden bir marka seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else if (string.IsNullOrEmpty(brandNameNewTextBox.Text)) // Yeni marka adı boşsa uyar
                    {
                        MessageBox.Show("İşleme devam etmek için lütfen yeni marka adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        if (brandId != null) // Seçilen marka ID’si varsa
                        {
                            var brandUpdate = new
                            {
                                Name = brandNameNewTextBox.Text, // Yeni marka adı
                            };

                            // Firebase’de markayı güncelle
                            await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/brands/{brandId}", brandUpdate);

                            // ComboBox ve stok ekranını güncelle
                            await LoadComboBoxData();
                            await stockScreenForm.LoadListDataBrand();

                            brandNameNewTextBox.Clear(); // Textbox temizle
                            InfoMessages.Information(); // Başarı mesajı
                        }
                        else
                            InfoMessages.Error(); // ID bulunamadıysa hata mesajı
                    }
                }
            }
            catch
            {
                InfoMessages.Error(); // Herhangi bir hata durumunda mesaj göster
            }
        }

        /*/ Click Event: Marka silme /*/
        private async void saveDeleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    if (brandDeleteComboBox.SelectedIndex == -1) // Marka seçilmemişse uyar
                    {
                        MessageBox.Show("Bu işlem için bir marka seçimi zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        string brandDeleteId = null;

                        // Firebase’den markaları yükle
                        await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/brands");

                        if (FireBaseService.data != null)
                        {
                            foreach (var item in FireBaseService.data)
                            {
                                if (item.Value["Name"].ToString() == brandDeleteComboBox.SelectedItem?.ToString())
                                    brandDeleteId = item.Key; // Silinecek marka ID’si
                            }
                        }

                        if (brandDeleteId != null)
                        {
                            // Kullanıcıdan onay al
                            DialogResult result = MessageBox.Show("Seçili kaydı kalıcı olarak silmek istediğinizden emin misiniz?", "İşlem Bekleniyor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (result == DialogResult.Yes)
                            {
                                // Firebase’den sil
                                await FireBaseService.client.DeleteAsync($"users/{UserInformation.userId}/brands/{brandDeleteId}");

                                // ComboBox ve stok ekranını güncelle
                                await LoadComboBoxData();
                                await stockScreenForm.LoadListDataBrand();
                                InfoMessages.Information();
                                brandDeleteId = null;
                            }
                            else
                                return;
                        }
                        else
                            InfoMessages.Error(); // ID bulunamadıysa hata mesajı
                    }
                }
            }
            catch
            {
                InfoMessages.Error(); // Hata durumunda mesaj
            }
        }

        /*/ Form Load Event: Form açıldığında ComboBox verilerini yükler /*/
        private async void Brand_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadComboBoxData(); // ComboBox’ları doldur
            }
            catch
            {
                InfoMessages.Error();
            }
        }

        /*/ Method: ComboBox verilerini Firebase’den çek ve doldur /*/
        public async Task LoadComboBoxData()
        {
            try
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync(); // İnternet bağlantısı kontrolü
                if (isConnected)
                {
                    // Önce eski verileri temizle
                    brandDeleteComboBox.Items.Clear();
                    brandUpdateComboBox.Items.Clear();

                    // Firebase’den markaları yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/brands");

                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            brandDeleteComboBox.Items.Add(item.Value["Name"]); // Silme combobox’ına ekle
                            brandUpdateComboBox.Items.Add(item.Value["Name"]); // Güncelleme combobox’ına ekle
                        }
                    }
                }
            }
            catch
            {
                InfoMessages.Error();
            }
        }
    }
}
