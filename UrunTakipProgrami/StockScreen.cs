using FireSharp.Response;
using Newtonsoft.Json;
using System.Drawing.Imaging;
using UrunTakipProgrami.Side_Pages.Stock_Screen;

namespace UrunTakipProgrami
{
    public partial class StockScreen : Form
    {
        public StockScreen()
        {
            InitializeComponent();
        }

        // Ana ekran formunu tutmak için property. Diğer ekranlardan MainScreen formuna erişmek için kullanılır.
        public MainScreen mainScreenForm { get; set; } = null!;

        // Kullanıcının seçtiği işlem türünü tutar (örneğin "Kasa Girişi" veya "Kasa Çıkışı").
        string selectedProcess = null;

        // Seçili ürünün ID bilgisini tutar.
        string productId = null;

        // Seçilen ürün görselinin Base64 formatındaki verisini tutar.
        // Örneğin, resmi veritabanına kaydetmek veya göstermek için kullanılabilir.
        private string selectedImageBase64 = null;

        // Seçilen ürün işleminin ID bilgisini tutar (örneğin stok hareketi, satış veya giriş çıkış işlemleri için).
        string productTransactionId = null;


        /*/ Load Event /*/
        private async void StockScreen_Load(object sender, EventArgs e)
        {
            try
            {
                // Ürün markalarını yükle ve ilgili dropdown/listelere ekle
                await LoadListDataBrand();

                // Ürün birimlerini yükle ve ilgili dropdown/listelere ekle
                await LoadListDataUnit();

                // Ürün kategorilerini yükle ve ilgili dropdown/listelere ekle
                await LoadListDataCategory();

                // Kullanıcının ürün listesini DataGridView'e yükle
                LoadListDataGrid(UserInformation.userId, productListData);

                // Kullanıcının ürün işlem (stok hareketleri) listesini DataGridView'e yükle
                LoadListTransactionDataGrid(UserInformation.userId, productTransactionsData);
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }
    

        /*/ Click Event /*/
        private void addCategoryButton_Click(object sender, EventArgs e)
        {
            Category category = new Category();
            category.stockScreenForm = this;
            category.Show();
        }
        private void addBrandButton_Click(object sender, EventArgs e)
        {
            Brand brand = new Brand();
            brand.stockScreenForm = this;
            brand.Show();
        }
        private void addUnitButton_Click(object sender, EventArgs e)
        {
            Unit unit = new Unit();
            unit.stockScreenForm = this;
            unit.Show();
        }
        private void stockInputButton_Click(object sender, EventArgs e)
        {
            StockInput stockInput = new StockInput();
            stockInput.stockScreenForm = this;
            stockInput.Show();
        }
        private void stockOutputButton_Click(object sender, EventArgs e)
        {
            StockOutput stockOutput = new StockOutput();
            stockOutput.stockScreenForm = this;
            stockOutput.Show();
        }
        private void stockEditButton_Click(object sender, EventArgs e)
        {
            StockEdit stockEdit = new StockEdit();
            stockEdit.stockScreenForm = this;
            stockEdit.Show();
        }

        //Yapılacak işlemlere göre gerekli butonlar, textboxların enabled özelliği değiştiriliyor.
        //Ayrıca yapılacak işlem belirleniyor ve butonlar, textboxlar ve pictureboxların özellikleri değiştiriliyor.
        private void addButton_Click(object sender, EventArgs e)
        {
            selectedProcess = "addProcess";
            productInformationGroupBox.Text = "Ürün Bilgileri (İşlem : Ürün Ekle)";
            addButton.Enabled = false;
            generateBarcodeNumberButton.Enabled = true;
            generateStockNumberButton.Enabled = true;
            saveButton.Enabled = true;
            deleteButton.Enabled = false;
            editButton.Enabled = false;
            cancelButton.Enabled = true;
            photoAddButton.Enabled = true;
            photoDeleteButton.Enabled = true;

            barcodeNumberTextBox.Enabled = true;
            stockNumberTextBox.Enabled = true;
            productNameTextBox.Enabled = true;
            categoryComboBox.Enabled = true;
            purchasePriceTextBox.Enabled = true;
            brandComboBox.Enabled = true;
            unitComboBox.Enabled = true;
            vatTextBox.Enabled = true;
            stockTextBox.Enabled = false;
            salesPriceTextBox.Enabled = true;

            ClearProductPhoto();
            ClearProductInputs();

            stockTextBox.Text = "0";
        }

        //Yapılacak işlemlere göre gerekli butonlar, textboxların enabled özelliği değiştiriliyor.
        //Ayrıca yapılacak işlem belirleniyor ve butonlar, textboxlar ve pictureboxların özellikleri değiştiriliyor.
        private void deleteButton_Click(object sender, EventArgs e)
        {
            selectedProcess = "deleteProcess";
            productInformationGroupBox.Text = "Ürün Bilgileri (İşlem : Ürün Sil)";
            addButton.Enabled = false;
            generateBarcodeNumberButton.Enabled = false;
            generateStockNumberButton.Enabled = false;
            saveButton.Enabled = true;
            deleteButton.Enabled = false;
            editButton.Enabled = false;
            cancelButton.Enabled = true;
            photoAddButton.Enabled = false;
            photoDeleteButton.Enabled = false;

            barcodeNumberTextBox.Enabled = false;
            stockNumberTextBox.Enabled = false;
            productNameTextBox.Enabled = false;
            categoryComboBox.Enabled = false;
            purchasePriceTextBox.Enabled = false;
            brandComboBox.Enabled = false;
            unitComboBox.Enabled = false;
            vatTextBox.Enabled = false;
            stockTextBox.Enabled = false;
            salesPriceTextBox.Enabled = false;
        }

        //Yapılacak işlemlere göre gerekli butonlar, textboxların enabled özelliği değiştiriliyor.
        //Ayrıca yapılacak işlem belirleniyor ve butonlar, textboxlar ve pictureboxların özellikleri değiştiriliyor.
        private void editButton_Click(object sender, EventArgs e)
        {
            selectedProcess = "editProcess";
            productInformationGroupBox.Text = "Ürün Bilgileri (İşlem : Ürün Düzenle)";
            addButton.Enabled = false;
            generateBarcodeNumberButton.Enabled = true;
            generateStockNumberButton.Enabled = true;
            saveButton.Enabled = true;
            deleteButton.Enabled = false;
            editButton.Enabled = false;
            cancelButton.Enabled = true;
            photoAddButton.Enabled = true;
            photoDeleteButton.Enabled = true;

            barcodeNumberTextBox.Enabled = true;
            stockNumberTextBox.Enabled = true;
            productNameTextBox.Enabled = true;
            categoryComboBox.Enabled = true;
            purchasePriceTextBox.Enabled = true;
            brandComboBox.Enabled = true;
            unitComboBox.Enabled = true;
            vatTextBox.Enabled = true;
            stockTextBox.Enabled = false;
            salesPriceTextBox.Enabled = true;
        }

        //Yapılacak işlemlere göre gerekli butonlar, textboxların enabled özelliği değiştiriliyor.
        //Ayrıca ve butonlar, textboxlar ve pictureboxların özellikleri değiştiriliyor.
        private void cancelButton_Click(object sender, EventArgs e)
        {
            addButton.Enabled = true;
            generateBarcodeNumberButton.Enabled = false;
            generateStockNumberButton.Enabled = false;
            saveButton.Enabled = false;
            editButton.Enabled = false;
            deleteButton.Enabled = false;
            cancelButton.Enabled = false;
            photoAddButton.Enabled = false;
            photoDeleteButton.Enabled = false;

            barcodeNumberTextBox.Enabled = false;
            stockNumberTextBox.Enabled = false;
            productNameTextBox.Enabled = false;
            categoryComboBox.Enabled = false;
            purchasePriceTextBox.Enabled = false;
            brandComboBox.Enabled = false;
            unitComboBox.Enabled = false;
            vatTextBox.Enabled = false;
            stockTextBox.Enabled = false;
            salesPriceTextBox.Enabled = false;

            productInformationGroupBox.Text = "Ürün Bilgileri (İşlem : Boş)";

            ClearProductPhoto();
            ClearProductInputs();
        }
        private async void transactionsDeleteButton_Click(object sender, EventArgs e)
        {
            // Eğer silinmek üzere seçilmiş bir ürün işlemi varsa
            if (productTransactionId != null)
            {
                // Kullanıcıya onay mesajı göster
                DialogResult result = new DialogResult();
                result = MessageBox.Show(
                    "Seçili veriyi kalıcı olarak silmek istediğinizden emin misiniz?",
                    "İşlem Bekleniyor",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // Kullanıcı "Evet" derse
                if (result == DialogResult.Yes)
                {
                    // Firebase üzerinde ilgili ürün işlem kaydını sil
                    await FireBaseService.client.DeleteAsync(
                        $"users/{UserInformation.userId}/stockTransaction/{productTransactionId}"
                    );

                    // Silme işleminden sonra ürün işlemleri tablosunu güncelle
                    LoadListTransactionDataGrid(UserInformation.userId, productTransactionsData);

                    // Seçili işlem ID'sini sıfırla
                    productTransactionId = null;

                    // Kullanıcıya işlem başarılı mesajı göster
                    InfoMessages.Information();
                }
                else
                    return; // Kullanıcı "Hayır" derse işlemi iptal et
            }
        }

        private async void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısını kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (!isConnected) return;

                // İşlem türü null ise hiçbir işlem yapma
                if (selectedProcess == null) return;

                // ===========================
                // 1️⃣ ÜRÜN EKLEME İŞLEMİ
                // ===========================
                if (selectedProcess == "addProcess")
                {
                    // Stok textbox boşsa sıfır yap
                    if (stockTextBox.Text == "")
                        stockTextBox.Text = "0";

                    // Tüm gerekli alanların dolu olduğunu kontrol et
                    if (!string.IsNullOrEmpty(barcodeNumberTextBox.Text) &&
                        !string.IsNullOrEmpty(stockNumberTextBox.Text) &&
                        !string.IsNullOrEmpty(productNameTextBox.Text) &&
                        !string.IsNullOrEmpty(categoryComboBox.Text) &&
                        !string.IsNullOrEmpty(purchasePriceTextBox.Text) &&
                        !string.IsNullOrEmpty(brandComboBox.Text) &&
                        !string.IsNullOrEmpty(unitComboBox.Text) &&
                        !string.IsNullOrEmpty(vatTextBox.Text) &&
                        !string.IsNullOrEmpty(stockTextBox.Text) &&
                        !string.IsNullOrEmpty(salesPriceTextBox.Text))
                    {
                        try
                        {
                            // Fiyatları double olarak al ve formatla
                            double salesBalance = double.Parse(salesPriceTextBox.Text);
                            double purchaseBalance = double.Parse(purchasePriceTextBox.Text);
                            string formattedSalesBalance = salesBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                            string formattedPurchaseBalance = purchaseBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                            // Yeni ürün objesi oluştur
                            var productAdd = new
                            {
                                Barcode = barcodeNumberTextBox.Text,
                                StockNumber = stockNumberTextBox.Text,
                                Name = productNameTextBox.Text,
                                Category = categoryComboBox.Text,
                                PurchasePrice = formattedPurchaseBalance,
                                Brand = brandComboBox.Text,
                                Unit = unitComboBox.Text,
                                VAT = double.Parse(vatTextBox.Text),
                                Stock = stockTextBox.Text,
                                SalesPrice = formattedSalesBalance,
                                SalesAmount = 0,
                                Image = selectedImageBase64,
                            };

                            // Ürün için benzersiz ID oluştur
                            string productId = Guid.NewGuid().ToString();

                            // Firebase path
                            string path = $"users/{UserInformation.userId}/products/{productId}";

                            // Ürünü Firebase'e ekle
                            await FireBaseService.client.SetAsync(path, productAdd);

                            // Inputları ve fotoğrafı temizle
                            ClearProductInputs();
                            ClearProductPhoto();

                            // DataGrid ve ana ekran istatistiklerini güncelle
                            LoadListDataGrid(UserInformation.userId, productListData);
                            mainScreenForm.LoadBestSellingProduct();
                            mainScreenForm.StockAndProductCount();

                            // Kullanıcıya bilgi mesajı
                            InfoMessages.Information();

                            // İşlem sonrası formu varsayılana döndür
                            objectEnable();
                            productInformationGroupBox.Text = "Ürün Bilgileri (İşlem : Ürün Boş)";
                        }
                        catch
                        {
                            InfoMessages.Error();
                        }
                    }
                    else
                    {
                        // Alan eksikse uyarı ver
                        MessageBox.Show("İşleme devam etmek için gerekli tüm alanları eksiksiz doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // ===========================
                // 2️⃣ ÜRÜN SİLME İŞLEMİ
                // ===========================
                else if (selectedProcess == "deleteProcess")
                {
                    // Barcode dolu mu kontrol et
                    if (!string.IsNullOrEmpty(barcodeNumberTextBox.Text))
                    {
                        try
                        {
                            string path = $"users/{UserInformation.userId}/products/{productId}";

                            // Firebase'den ürünü sil
                            await FireBaseService.client.DeleteAsync(path);

                            // Inputları ve fotoğrafı temizle
                            ClearProductInputs();
                            ClearProductPhoto();

                            // DataGrid ve ana ekran istatistiklerini güncelle
                            LoadListDataGrid(UserInformation.userId, productListData);
                            mainScreenForm.LoadBestSellingProduct();
                            mainScreenForm.StockAndProductCount();

                            // Kullanıcıya bilgi mesajı
                            InfoMessages.Information();

                            // İşlem sonrası formu varsayılana döndür
                            objectEnable();
                            productInformationGroupBox.Text = "Ürün Bilgileri (İşlem : Ürün Boş)";
                        }
                        catch
                        {
                            InfoMessages.Error();
                        }
                    }
                    else
                    {
                        // Alan eksikse uyarı ver
                        MessageBox.Show("İşleme devam etmek için gerekli tüm alanları eksiksiz doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // ===========================
                // 3️⃣ ÜRÜN DÜZENLEME İŞLEMİ
                // ===========================
                else if (selectedProcess == "editProcess")
                {
                    // Tüm gerekli alanların dolu olduğunu kontrol et
                    if (!string.IsNullOrEmpty(barcodeNumberTextBox.Text) &&
                        !string.IsNullOrEmpty(stockNumberTextBox.Text) &&
                        !string.IsNullOrEmpty(productNameTextBox.Text) &&
                        !string.IsNullOrEmpty(categoryComboBox.Text) &&
                        !string.IsNullOrEmpty(purchasePriceTextBox.Text) &&
                        !string.IsNullOrEmpty(brandComboBox.Text) &&
                        !string.IsNullOrEmpty(unitComboBox.Text) &&
                        !string.IsNullOrEmpty(vatTextBox.Text) &&
                        !string.IsNullOrEmpty(stockTextBox.Text) &&
                        !string.IsNullOrEmpty(salesPriceTextBox.Text))
                    {
                        try
                        {
                            // Fiyatları double olarak al ve formatla
                            double salesBalance = double.Parse(salesPriceTextBox.Text);
                            double purchaseBalance = double.Parse(purchasePriceTextBox.Text);
                            string formattedSalesBalance = salesBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                            string formattedPurchaseBalance = purchaseBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                            // Ürün güncelleme objesi oluştur
                            var productUpdate = new
                            {
                                Barcode = barcodeNumberTextBox.Text,
                                StockNumber = stockNumberTextBox.Text,
                                Name = productNameTextBox.Text,
                                Category = categoryComboBox.Text,
                                PurchasePrice = formattedPurchaseBalance,
                                Brand = brandComboBox.Text,
                                Unit = unitComboBox.Text,
                                VAT = double.Parse(vatTextBox.Text),
                                Stock = stockTextBox.Text,
                                SalesPrice = formattedSalesBalance,
                                Image = selectedImageBase64,
                            };

                            string path = $"users/{UserInformation.userId}/products/{productId}";

                            // Firebase'deki ürünü güncelle
                            await FireBaseService.client.UpdateAsync(path, productUpdate);

                            // Inputları ve fotoğrafı temizle
                            ClearProductInputs();
                            ClearProductPhoto();

                            // DataGrid ve ana ekran istatistiklerini güncelle
                            LoadListDataGrid(UserInformation.userId, productListData);
                            mainScreenForm.LoadBestSellingProduct();
                            mainScreenForm.StockAndProductCount();

                            // Kullanıcıya bilgi mesajı
                            InfoMessages.Information();

                            // İşlem sonrası formu varsayılana döndür
                            objectEnable();
                            productInformationGroupBox.Text = "Ürün Bilgileri (İşlem : Ürün Boş)";
                        }
                        catch
                        {
                            InfoMessages.Error();
                        }
                    }
                    else
                    {
                        // Alan eksikse uyarı ver
                        MessageBox.Show("İşleme devam etmek için gerekli tüm alanları eksiksiz doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            catch
            {
                InfoMessages.Error();
            }
        }

        private void photoAddButton_Click(object sender, EventArgs e)
        {
            // Maksimum resim boyutu (pixel)
            const int MAX_SIZE = 250;
            // JPEG kalite oranı (%)
            const long JPEG_QUALITY = 80;

            // OpenFileDialog ile kullanıcıdan resim seçmesini sağla
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Desteklenen resim formatlarını filtrele
                ofd.Filter = "Tüm Resimler|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|Tüm Dosyalar|*.*";

                if (ofd.ShowDialog() == DialogResult.OK) // Kullanıcı bir dosya seçtiyse
                {
                    Image originalImage = null; // Orijinal resmi tutacak değişken
                    Image resizedImage = null;  // Yeniden boyutlandırılmış resmi tutacak değişken

                    try
                    {
                        // Eğer PictureBox'ta zaten bir resim varsa önce onu temizle
                        if (productPhotoPictureBox.Image != null)
                        {
                            productPhotoPictureBox.Image.Dispose();
                            productPhotoPictureBox.Image = null;
                        }

                        // Seçilen resmi güvenli şekilde yükle
                        originalImage = TryLoadImageSafe(ofd.FileName);

                        // Resim yüklenemediyse kullanıcıyı bilgilendir
                        if (originalImage == null)
                        {
                            MessageBox.Show("Bu dosya geçerli bir resim formatında değil veya desteklenmiyor.",
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Resmi MAX_SIZE boyutuna göre yeniden boyutlandır
                        resizedImage = ResizeImage(originalImage, MAX_SIZE, MAX_SIZE);

                        // Orijinal resmi artık kullanmayacağımız için bellekten temizle
                        originalImage.Dispose();
                        originalImage = null;

                        // PictureBox'a yeniden boyutlandırılmış resmi ata
                        productPhotoPictureBox.Image = resizedImage;

                        // Resmi Base64 formatına çevir ve kaliteyi ayarla
                        selectedImageBase64 = ImageToJpegBase64(resizedImage, quality: JPEG_QUALITY);
                    }
                    catch (Exception ex) // Hata olursa kullanıcıya göster
                    {
                        if (originalImage != null) originalImage.Dispose();

                        MessageBox.Show("Resim yüklenirken hata: " + ex.Message,
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void photoDeleteButton_Click(object sender, EventArgs e)
        {
            ClearProductPhoto();
        }
        private void generateBarcodeNumberButton_Click(object sender, EventArgs e)
        {
            string barcodeNumber = null; // Oluşturulacak barkod numarasını tutacak değişken
            Random random = new Random(); // Rastgele sayı üretmek için Random nesnesi

            // 11 haneli bir barkod oluştur
            for (int i = 1; i <= 13; i++)
            {
                // 0 ile 9 arasında rastgele sayı üret
                int number = random.Next(0, 9);

                // Sayıyı string olarak barcodeNumber değişkenine ekle
                barcodeNumber += number.ToString();
            }

            // Eğer barcodeNumber başarılı şekilde oluşturulduysa TextBox'a yaz
            if (barcodeNumber != null)
                barcodeNumberTextBox.Text = barcodeNumber;
            else
            {
                // Hiç oluşturulamadıysa kullanıcıya hata göster
                InfoMessages.Error();
                return;
            }
        }

        private void generateStockNumberButton_Click(object sender, EventArgs e)
        {
            string stockNumber = null; // Oluşturulacak stok numarasını tutacak değişken
            Random random = new Random(); // Rastgele sayı üretmek için Random nesnesi

            // 8 haneli bir stok numarası oluştur
            for (int i = 1; i <= 8; i++)
            {
                // 0 ile 9 arasında rastgele sayı üret
                int number = random.Next(0, 9);

                // Sayıyı string olarak stockNumber değişkenine ekle
                stockNumber += number.ToString();
            }

            // Eğer stockNumber başarılı şekilde oluşturulduysa TextBox'a yaz
            if (stockNumber != null)
                stockNumberTextBox.Text = stockNumber;
            else
            {
                // Hiç oluşturulamadıysa kullanıcıya hata göster
                InfoMessages.Error();
                return;
            }
        }


        /*/ KeyPress Event /*/
        private void barcodeNumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
        private void stockNumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
        private void stockTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
        private void purchasePriceTextBox_KeyPress(object sender, KeyPressEventArgs e)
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
                if (purchasePriceTextBox.Text.Contains(','))
                {
                    e.Handled = true;
                    return;
                }
                return;
            }

            e.Handled = true;
        }
        private void salesPriceTextBox_KeyPress(object sender, KeyPressEventArgs e)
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
                if (salesPriceTextBox.Text.Contains(','))
                {
                    e.Handled = true;
                    return;
                }
                return;
            }

            e.Handled = true;
        }
        private void vatTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        /*/ Methods /*/
        // Kullanıcının ürün listesini DataGridView'e yükleyen asenkron metot
        public async void LoadListDataGrid(string userId, DataGridView dataGridView)
        {
            try
            {
                // İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // FireBase üzerinden kullanıcı ürün verilerini çek
                    await FireBaseService.LoadDataAsync($"users/{userId}/products");

                    // DataGridView'i temizle
                    dataGridView.Rows.Clear();
                    dataGridView.Columns.Clear();

                    // DataGridView sütunlarını ekle
                    dataGridView.Columns.Add("productId", "Ürün ID");
                    dataGridView.Columns.Add("barcodeNumber", "Barkod Numarası");
                    dataGridView.Columns.Add("productName", "Ürün Adı");
                    dataGridView.Columns.Add("stockNumber", "Stok Numarası");
                    dataGridView.Columns.Add("category", "Kategori");
                    dataGridView.Columns.Add("salesPrice", "Satış Fiyatı");
                    dataGridView.Columns.Add("brand", "Marka");
                    dataGridView.Columns.Add("unit", "Birim");
                    dataGridView.Columns.Add("purchasePrice", "Alış Fiyatı");
                    dataGridView.Columns.Add("vat", "KDV (%)");
                    dataGridView.Columns.Add("stock", "Stok");
                    dataGridView.Columns.Add("image", "Resim"); // Resim sütunu ancak görüntülenmeyecek

                    // FireBase’den veri varsa DataGridView'e ekle
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            dataGridView.Rows.Add(
                                item.Key,                    // Ürün ID
                                item.Value["Barcode"],       // Barkod numarası
                                item.Value["Name"],          // Ürün adı
                                item.Value["StockNumber"],   // Stok numarası
                                item.Value["Category"],      // Kategori
                                item.Value["SalesPrice"],    // Satış fiyatı
                                item.Value["Brand"],         // Marka
                                item.Value["Unit"],          // Birim
                                item.Value["PurchasePrice"], // Alış fiyatı
                                item.Value["VAT"],           // KDV
                                item.Value["Stock"]          // Stok miktarı
                                                             // Resim sütunu eklenmedi çünkü görüntü olarak kullanılmıyor
                            );
                        }
                    }

                    // Resim sütunu görünür olmasın
                    dataGridView.Columns[11].Visible = false;
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya bilgi ver
                InfoMessages.Error();
            }
        }

        // Kullanıcının stok işlemlerini (transaction) DataGridView'e yükleyen asenkron metot
        public async void LoadListTransactionDataGrid(string userId, DataGridView dataGridView)
        {
            try
            {
                // İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // FireBase üzerinden kullanıcı stok işlemlerini çek
                    await FireBaseService.LoadDataAsync($"users/{userId}/stockTransaction");

                    // DataGridView'i temizle
                    dataGridView.Rows.Clear();
                    dataGridView.Columns.Clear();

                    // DataGridView sütunlarını ekle
                    dataGridView.Columns.Add("ProductId", "Ürün ID");           // Ürün ID (görünmez olacak)
                    dataGridView.Columns.Add("Name", "Ürün Adı");              // Ürün adı
                    dataGridView.Columns.Add("StockNumber", "Stok Kodu");      // Stok numarası/kodu
                    dataGridView.Columns.Add("Transaction", "İşlem");          // Yapılan işlem (ekleme, silme, güncelleme)
                    dataGridView.Columns.Add("Stock", "Stok");                 // İşlem sonrası stok miktarı
                    dataGridView.Columns.Add("StockDescription", "Açıklama");  // İşlem açıklaması
                    dataGridView.Columns.Add("Time", "Tarih");                 // İşlem zamanı

                    // FireBase’den veri varsa DataGridView’e ekle
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            dataGridView.Rows.Add(
                                item.Key,                 // İşlem ID
                                item.Value["Name"],       // Ürün adı
                                item.Value["StockNumber"],// Stok kodu
                                item.Value["Transaction"],// İşlem türü
                                item.Value["Stock"],      // Stok miktarı
                                item.Value["StockDescription"], // Açıklama
                                item.Value["Time"]        // İşlem zamanı
                            );
                        }
                    }

                    // Ürün ID sütunu görünmesin
                    dataGridView.Columns[0].Visible = false;
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya bilgi ver
                InfoMessages.Error();
            }
        }

        // Kullanıcıya ait birim (unit) listesini FireBase'den çekip ComboBox'a yükleyen asenkron metot
        public async Task LoadListDataUnit()
        {
            try
            {
                // İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Önce ComboBox içeriğini temizle
                    unitComboBox.Items.Clear();

                    // FireBase üzerinden kullanıcıya ait birimleri yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/units");

                    // Veri varsa ComboBox'a ekle
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            // Her bir birim adı ComboBox'a eklenir
                            unitComboBox.Items.Add(item.Value["Name"]);
                        }
                    }
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya bilgi ver
                InfoMessages.Error();
            }
        }

        // Kullanıcıya ait kategori listesini FireBase'den çekip ComboBox'a yükleyen asenkron metot
        public async Task LoadListDataCategory()
        {
            try
            {
                // İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Önce ComboBox içeriğini temizle
                    categoryComboBox.Items.Clear();

                    // FireBase üzerinden kullanıcıya ait kategorileri yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/categories");

                    // Veri varsa ComboBox'a ekle
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            // Her bir kategori adı ComboBox'a eklenir
                            categoryComboBox.Items.Add(item.Value["Name"]);
                        }
                    }
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya bilgi ver
                InfoMessages.Error();
            }
        }

        public async Task LoadListDataBrand()
        {
            try
            {
                // İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Marka ComboBox içeriğini temizle
                    brandComboBox.Items.Clear();

                    // FireBase'den kullanıcıya ait marka verilerini yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/brands");

                    // Veri varsa her bir markayı ComboBox'a ekle
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                            brandComboBox.Items.Add(item.Value["Name"]);
                    }
                }
            }
            catch
            {
                // Hata oluşursa kullanıcıyı bilgilendir
                InfoMessages.Error();
            }
        }
        private void objectEnable()
        {
            addButton.Enabled = true;
            generateBarcodeNumberButton.Enabled = false;
            generateStockNumberButton.Enabled = false;
            saveButton.Enabled = false;
            cancelButton.Enabled = false;
            photoAddButton.Enabled = false;
            photoDeleteButton.Enabled = false;

            barcodeNumberTextBox.Enabled = false;
            stockNumberTextBox.Enabled = false;
            productNameTextBox.Enabled = false;
            categoryComboBox.Enabled = false;
            purchasePriceTextBox.Enabled = false;
            brandComboBox.Enabled = false;
            unitComboBox.Enabled = false;
            vatTextBox.Enabled = false;
            stockTextBox.Enabled = false;
            salesPriceTextBox.Enabled = false;
        }

        // Ürün bilgisi giriş alanlarını temizler.
        // Ürün ekleme, güncelleme veya silme işlemi sonrası formu varsayılan haline getirir.
        private void ClearProductInputs()
        {
            barcodeNumberTextBox.Text = "";
            stockNumberTextBox.Text = "";
            productNameTextBox.Text = "";
            categoryComboBox.SelectedIndex = -1;
            purchasePriceTextBox.Text = "";
            brandComboBox.SelectedIndex = -1;
            unitComboBox.SelectedIndex = -1;
            vatTextBox.Text = "";
            stockTextBox.Text = "";
            salesPriceTextBox.Text = "";
        }
        /// Ürün fotoğrafını temizler.
        /// PictureBox içindeki resmi kaldırır ve Base64 değişkenini sıfırlar.
        private void ClearProductPhoto()
        {
            // Eğer PictureBox içinde bir resim varsa, belleği boşalt
            if (productPhotoPictureBox.Image != null)
                productPhotoPictureBox.Image.Dispose();

            // PictureBox'ı boş hale getir
            productPhotoPictureBox.Image = null;

            // Seçili resmi Base64 olarak tutan değişkeni sıfırla
            selectedImageBase64 = null;
        }

        /// Verilen resmi, maksimum genişlik ve yükseklik değerlerini aşmayacak şekilde orantılı olarak yeniden boyutlandırır.
        private Image ResizeImage(Image img, int maxWidth, int maxHeight)
        {
            // Başlangıçta yeni boyutlar, orijinal resmin boyutlarıdır
            int newWidth = img.Width;
            int newHeight = img.Height;

            // Eğer resim belirtilen maksimum değerleri aşıyorsa
            if (img.Width > maxWidth || img.Height > maxHeight)
            {
                // Yatay ve dikey ölçekleme oranlarını hesapla
                double ratioX = (double)maxWidth / img.Width;
                double ratioY = (double)maxHeight / img.Height;

                // En küçük oranı kullanarak resmi orantılı küçült
                double ratio = Math.Min(ratioX, ratioY);
                newWidth = (int)(img.Width * ratio);
                newHeight = (int)(img.Height * ratio);
            }

            // Yeni boyutlarda boş bir Bitmap oluştur
            Bitmap newImage = new Bitmap(newWidth, newHeight);

            // Grafik nesnesi ile resmi yüksek kaliteli biçimde yeni boyuta çiz
            using (Graphics g = Graphics.FromImage(newImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, newWidth, newHeight);
            }

            // Yeniden boyutlandırılmış resmi döndür
            return newImage;
        }

        /// Belirtilen dosya yolundan güvenli bir şekilde resim yükler.
        /// Dosya resim formatında değilse veya hata oluşursa null döner.
        private Image TryLoadImageSafe(string path)
        {
            try
            {
                // Dosyanın tüm baytlarını oku
                byte[] fileBytes = File.ReadAllBytes(path);

                // Baytları bir MemoryStream'e yaz
                using (MemoryStream ms = new MemoryStream(fileBytes))
                {
                    // Resmi MemoryStream üzerinden oluştur
                    // ikinci parametre: useEmbeddedColorManagement = true
                    // üçüncü parametre: validateImageData = true
                    Image img = Image.FromStream(ms, true, true);

                    // Resmi döndür
                    return img;
                }
            }
            catch
            {
                // Herhangi bir hata oluşursa null döndür (geçersiz dosya veya okuma hatası)
                return null;
            }
        }

        /// Verilen Image nesnesini JPEG formatında Base64 string olarak döndürür.
        private string ImageToJpegBase64(Image image, long quality = 80)
        {
            // Image null ise null döndür
            if (image == null) return null;

            // JPEG formatı için uygun encoder'ı al
            ImageCodecInfo jgpEncoder = GetEncoder(ImageFormat.Jpeg);
            if (jgpEncoder == null) return null;

            // Encoder parametrelerini oluştur (sadece kalite parametresi ile)
            using (EncoderParameters encoderParameters = new EncoderParameters(1))
            {
                EncoderParameter encoderParameter = new EncoderParameter(
                    System.Drawing.Imaging.Encoder.Quality, quality);

                encoderParameters.Param[0] = encoderParameter;

                // Resmi MemoryStream'e kaydet
                using (MemoryStream ms = new MemoryStream())
                {
                    image.Save(ms, jgpEncoder, encoderParameters);

                    // Stream'deki byte'ları Base64 string'e çevir
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// Verilen ImageFormat için uygun ImageCodecInfo nesnesini döndürür.
        private ImageCodecInfo GetEncoder(ImageFormat format)
        {
            // Sistemde yüklü olan tüm image codec'lerini al
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

            // Her codec'i kontrol et
            foreach (ImageCodecInfo codec in codecs)
            {
                // FormatID, verilen formatın GUID'i ile eşleşiyorsa bu codec'i döndür
                if (codec.FormatID == format.Guid)
                    return codec;
            }

            // Eğer uygun codec bulunamazsa null döndür
            return null;
        }

        /// Base64 formatındaki bir resmi Image nesnesine çevirir.
        private Image Base64ToImage(string base64String)
        {
            // Eğer Base64 string boş veya null ise null döndür
            if (string.IsNullOrEmpty(base64String))
                return null;

            try
            {
                // Base64 string'i byte dizisine çevir
                byte[] imageBytes = Convert.FromBase64String(base64String);

                // Byte dizisinden MemoryStream oluştur
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    // MemoryStream'ten Image oluştur
                    Image image = Image.FromStream(ms);

                    // MemoryStream kullanımı sona erdiğinde resmi güvenli bir şekilde döndürmek için Clone et
                    return (Image)image.Clone();
                }
            }
            catch
            {
                // Hata oluşursa null döndür
                return null;
            }
        }

        /// Ürün bilgilerini kullanarak ComboBox'lardaki seçimleri ayarlar.
        private void FillComboBoxes(string category, string brand, string unit)
        {
            // Category ComboBox'ta verilen kategoriye karşılık gelen index'i bul
            int categoryIndex = categoryComboBox.FindStringExact(category);
            // Eğer bulunduysa index'i ata, yoksa -1 (seçili yok) bırak
            categoryComboBox.SelectedIndex = (categoryIndex != -1) ? categoryIndex : -1;

            // Brand ComboBox için aynı işlem
            int brandIndex = brandComboBox.FindStringExact(brand);
            brandComboBox.SelectedIndex = (brandIndex != -1) ? brandIndex : -1;

            // Unit ComboBox için aynı işlem
            int unitIndex = unitComboBox.FindStringExact(unit);
            unitComboBox.SelectedIndex = (unitIndex != -1) ? unitIndex : -1;
        }


        /*/ TextChanged Event /*/
        private void searchProductTextBox_TextChanged(object sender, EventArgs e)
        {
            productDataTimer.Start();
        }
        private void productTransactionsSearchTextBox_TextChanged(object sender, EventArgs e)
        {
            productTransactionDataTimer.Start();
        }

        /*/ CellClick Event /*/
        /// DataGridView'deki ürün seçildiğinde bilgileri form alanlarına yükler.
        private async void productListData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Eğer DataGridView’de en az bir satır varsa devam et
            if (productListData.Rows.Count > 0)
            {
                // Geçerli satır null değilse
                if (productListData.CurrentRow != null)
                {
                    // İnternet bağlantısı var mı kontrol et
                    bool isConnected = await NetworkConnection.IsConnectedAsync();
                    if (isConnected)
                    {
                        // Seçilen ürünün productId’sini al
                        productId = productListData.CurrentRow.Cells["productId"].Value.ToString() ?? "";

                        // Firebase’den ürün bilgilerini getir
                        FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/products/{productId}");

                        // JSON cevabını dinamik objeye çevir
                        dynamic data = JsonConvert.DeserializeObject(response.Body);

                        if (data != null)
                        {
                            // Ürün bilgilerini ilgili textbox ve combobox’lara doldur
                            barcodeNumberTextBox.Text = data.Barcode;
                            stockNumberTextBox.Text = data.StockNumber;
                            productNameTextBox.Text = data.Name;
                            purchasePriceTextBox.Text = data.PurchasePrice;
                            vatTextBox.Text = data.VAT;
                            stockTextBox.Text = data.Stock;
                            salesPriceTextBox.Text = data.SalesPrice;

                            // ComboBox’ları doldur (kategori, marka, birim)
                            FillComboBoxes(data.Category.ToString(), data.Brand.ToString(), data.Unit.ToString());

                            // Ürün fotoğrafını Base64’den Image’a çevir ve göster
                            string fetchedBase64String = data.Image?.ToString();
                            if (productPhotoPictureBox.Image != null)
                            {
                                productPhotoPictureBox.Image.Dispose();
                            }
                            productPhotoPictureBox.Image = Base64ToImage(fetchedBase64String);

                            selectedImageBase64 = fetchedBase64String;

                            // Buton ve grup kutusu ayarları
                            editButton.Enabled = true;
                            saveButton.Enabled = false;
                            addButton.Enabled = false;
                            cancelButton.Enabled = true;
                            deleteButton.Enabled = true;

                            productInformationGroupBox.Text = "Ürün Bilgileri (İşlem : Boş)";

                            // TextBox ve ComboBox’ları salt okunur yap
                            barcodeNumberTextBox.Enabled = false;
                            stockNumberTextBox.Enabled = false;
                            generateBarcodeNumberButton.Enabled = false;
                            generateStockNumberButton.Enabled = false;
                            productNameTextBox.Enabled = false;
                            categoryComboBox.Enabled = false;
                            purchasePriceTextBox.Enabled = false;
                            brandComboBox.Enabled = false;
                            unitComboBox.Enabled = false;
                            vatTextBox.Enabled = false;
                            stockTextBox.Enabled = false;
                            salesPriceTextBox.Enabled = false;
                        }
                    }
                }
            }
        }

        /// DataGridView’deki bir stok işlem satırı tıklandığında seçilen işlem ID’sini alır.
        private void productTransactionsData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Eğer DataGridView’de en az bir satır varsa
            if (productTransactionsData.Rows.Count > 0)
            {
                // Geçerli satırdaki ProductId hücresinin değerini al ve değişkene ata
                productTransactionId = productTransactionsData.CurrentRow.Cells["ProductId"].Value.ToString() ?? "";
            }
        }


        /*/ Tick Event /*/
        private async void productDataTimer_Tick(object sender, EventArgs e)
        {
            // Timer'ı durdur. Böylece bu metod tekrar tekrar çalışmaz
            productDataTimer.Stop();

            // Eğer arama kutusuna girilen metin uzunluğu 11 ise (muhtemelen barkod numarası)
            if (searchProductTextBox.TextLength == 13)
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Firebase’den ürün verilerini çek
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products");

                    // Tüm ürünleri kontrol et
                    foreach (var item in FireBaseService.data)
                    {
                        // Eğer barkod eşleşiyorsa
                        if (item.Value["Barcode"].ToString() == searchProductTextBox.Text)
                        {
                            try
                            {
                                // DataGridView’i temizle
                                productListData.Rows.Clear();

                                // Eşleşen ürünü DataGridView’e ekle
                                productListData.Rows.Add(
                                    item.Key,
                                    item.Value["Barcode"],
                                    item.Value["StockNumber"],
                                    item.Value["Name"],
                                    item.Value["Category"],
                                    item.Value["PurchasePrice"],
                                    item.Value["Brand"],
                                    item.Value["Unit"],
                                    item.Value["VAT"],
                                    item.Value["Stock"],
                                    item.Value["SalesPrice"],
                                    item.Value["Image"]
                                );

                                // Resim sütununu gizle
                                productListData.Columns[11].Visible = false;
                            }
                            catch
                            {
                                InfoMessages.Error();
                            }
                        }
                    }
                    return;
                }
            }
            else // Eğer barkod aranmıyorsa (yani metin uzunluğu 11 değil)
            {
                try
                {
                    bool isConnected = await NetworkConnection.IsConnectedAsync();
                    if (isConnected)
                    {
                        // DataGridView’i temizle
                        productListData.Rows.Clear();

                        // Tüm ürünleri yükle
                        await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products");
                        if (FireBaseService.data != null)
                        {
                            foreach (var item in FireBaseService.data)
                            {
                                productListData.Rows.Add(
                                    item.Key,
                                    item.Value["Barcode"],
                                    item.Value["Name"],
                                    item.Value["StockNumber"],
                                    item.Value["Category"],
                                    item.Value["SalesPrice"],
                                    item.Value["Brand"],
                                    item.Value["Unit"],
                                    item.Value["PurchasePrice"],
                                    item.Value["VAT"],
                                    item.Value["Stock"]
                                );
                            }
                            return;
                        }
                    }
                }
                catch
                {
                    InfoMessages.Error();
                }
            }
        }

        private async void productTransactionDataTimer_Tick(object sender, EventArgs e)
        {
            // Timer'ı durdur, böylece metod tekrar tekrar tetiklenmez
            productTransactionDataTimer.Stop();

            // Önce DataGridView'i temizle
            productTransactionsData.Rows.Clear();

            // Eğer arama kutusuna girilen metin uzunluğu 8 ise (muhtemelen stok kodu)
            if (productTransactionsSearchTextBox.TextLength == 8)
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Firebase’den stok işlemlerini çek
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/stockTransaction");

                    // Her bir stok işlemini kontrol et
                    foreach (var item in FireBaseService.data)
                    {
                        // Eğer stok kodu eşleşiyorsa DataGridView’e ekle
                        if (item.Value["StockNumber"].ToString() == productTransactionsSearchTextBox.Text)
                        {
                            productTransactionsData.Rows.Add(
                                item.Key,
                                item.Value["Name"],
                                item.Value["StockNumber"],
                                item.Value["Transaction"],
                                item.Value["Stock"],
                                item.Value["StockDescription"],
                                item.Value["Time"]
                            );

                            // ID sütununu gizle
                            productTransactionsData.Columns[0].Visible = false;
                        }
                    }
                }
            }
            else // Eğer arama kutusu boş veya 8 karakterden farklıysa
            {
                try
                {
                    bool isConnected = await NetworkConnection.IsConnectedAsync();
                    if (isConnected)
                    {
                        // DataGridView'i temizle
                        productTransactionsData.Rows.Clear();

                        // Tüm stok işlemlerini yükle
                        await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/stockTransaction");
                        if (FireBaseService.data != null)
                        {
                            foreach (var item in FireBaseService.data)
                            {
                                productTransactionsData.Rows.Add(
                                    item.Key,
                                    item.Value["Name"],
                                    item.Value["StockNumber"],
                                    item.Value["Transaction"],
                                    item.Value["Stock"],
                                    item.Value["StockDescription"],
                                    item.Value["Time"]
                                );

                                // ID sütununu gizle
                                productTransactionsData.Columns[0].Visible = false;
                            }
                            return;
                        }
                    }
                }
                catch
                {
                    // Herhangi bir hata durumunda kullanıcıya mesaj göster
                    InfoMessages.Error();
                }
            }
        }
    }
}