using FireSharp.Response;
using iText.IO.Font;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Newtonsoft.Json;
using System.Data;
using System.Globalization;
using System.Xml;
using UrunTakipProgrami.Side_Pages.FastSale_Screen;
using Path = System.IO.Path;

namespace UrunTakipProgrami
{
    public partial class FastSaleScreen : Form
    {
        public FastSaleScreen()
        {
            InitializeComponent();
        }

        //MainScreen'e erişebilmemiz için gereken proporty
        //MainScreen'e içindeki bir kaç metod vb. yapıları kullanabilmek için erişmek istiyoruz.
        public MainScreen mainScreenForm { get; set; } = null!;
        //SafeScreen'e erişebilmemiz için gereken proporty
        //SafeScreen'e içindeki bir kaç metod vb. yapıları kullanabilmek için erişmek istiyoruz.
        public SafeScreen safeScreenForm { get; set; } = null!;

        //Seçilmiş olan ürün listesi.
        //productsData DataGridView'inden seçtiğimiz ürünleri ayırmak için gereken liste yapısı.
        private List<SelectedProduct> SelectedProductToList = new List<SelectedProduct>();
        //Ürünler listesi.
        //productsData DataGridView'ine veri tabanımızdaki verileri aktarmak için gereken liste yapısı.
        //Not: Bu yapıyı kullanmamızın asıl sebebi ürün seçtiğimizde ve stok artırdığımızda listedede düşüyor bunu sağlamak için bu liste yapısı kullanmamız gerekiyor.
        private List<Product> ProductToList = new List<Product>();

        /*/ Load Events /*/
        private async void FastSaleScreen_Load(object sender, EventArgs e)
        {
            try
            {
                //İnternet bağlantısını kontrol ediyor.
                //Eğer internet var ise işlem yapıyor. İnternet bağlantısı sağlanamıyorsa hiç bir işlem yapılmıyor.
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    //Ürünleri DataGridView'e eklemek için gereken metod.
                    ProductAddToList();
                    //Kasa isimlerini ComboBox nesnesine aktarmak için gereken metod.
                    LoadSafeData();

                    mainScreenForm = MainScreen.Instance;
                }
            }
            catch
            {
                InfoMessages.Error();
            }
        }

        /*/ SelectedIndexChanged Events /*/
        private async void safeListComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    //Oluşturduğumuz özel bir sınıf sayesinde (FireBaseService.cs) veri çekme vb. işlemlerimizi daha kısa yoldan optimize bir şekilde gerçekleştiriyoruz.
                    //Bu oluşturduğumuz sınıfın içerisindeki metod (LoadDataAsync(string url)) sayesinde veri çekme ve okuma işlemlerimizi gerçekleştiriyoruz.
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                    //FireBaseService.data boş değilse (null değilse) işleme devam eder.
                    if (FireBaseService.data != null)
                    {
                        //foreach döngüsü sayesinde veri tabanımızdaki "users/{UserInformation.userId}/safes" yol sayesinde istediğimiz verileri okuyabiliyoruz.
                        foreach (var item in FireBaseService.data)
                        {
                            //"users/{UserInformation.userId}/safes" yolu altındaki "Name" alanlarını geziyor. ComboBox'tan seçtiğimiz veri ile eşleşirse o verinin key numarasını alıyor.
                            //Kısaca ComboBox'tan seçtiğimiz ürünün key numarası alınıyor. ve safeId değişkenine aktarıyor.
                            if (item.Value["Name"].ToString() == safeListComboBox.SelectedItem?.ToString())
                                safeId = item.Key;
                        }
                    }
                }
            }
            catch
            {
                InfoMessages.Error();
            }
        }

        /*/ Click Events /*/
        private void barcodeEntryKeyboard_One_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "1";
        }
        private void barcodeEntryKeyboard_Two_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "2";
        }
        private void barcodeEntryKeyboard_Three_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "3";
        }
        private void barcodeEntryKeyboard_Four_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "4";
        }
        private void barcodeEntryKeyboard_Five_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "5";
        }
        private void barcodeEntryKeyboard_Six_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "6";
        }
        private void barcodeEntryKeyboard_Seven_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "7";
        }
        private void barcodeEntryKeyboard_Eight_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "8";
        }
        private void barcodeEntryKeyboard_Nine_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "9";
        }
        private void barcodeEntryKeyboard_Zero_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text += "0";
        }
        private void barcodeEntryKeyboard_Clear_Button_Click(object sender, EventArgs e)
        {
            searchedProductBarcodeTextBox.Text = "";
        }
        private void barcodeEntryKeyboard_Delete_Button_Click(object sender, EventArgs e)
        {
            //searchedProductBarcodeTextBox yazı uzunluğu 0'dan büyük ise işlem yaptırıyor.
            if (searchedProductBarcodeTextBox.TextLength > 0)
            {
                //Bu kod satırları her barcodeEntryKeyboard_Delete_Button butonuna basıldığında en sağından karakterleri bir bir siliyor.
                searchedProductBarcodeTextBox.Text = searchedProductBarcodeTextBox.Text.Substring(0, searchedProductBarcodeTextBox.Text.Length - 1);
                searchedProductBarcodeTextBox.SelectionStart = searchedProductBarcodeTextBox.Text.Length;
            }
        }
        private async void confirmOrderButton_Click(object sender, EventArgs e)
        {
            try
            {
                //İnternet bağlantısı olup olmadığını kontrol eder.
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    //selectedProductData DataGridView’inde hiç satır yoksa uyarı mesajı verir.
                    if (selectedProductData.Rows.Count == 0)
                    {
                        MessageBox.Show("Siparişi onaylayabilmek için sepetinize en az bir ürün eklemelisiniz.",
                                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        //Satıcı adı, alıcı adı ve fatura numarası boş bırakılmışsa uyarı verir.
                        if (string.IsNullOrEmpty(sellerNameTextBox.Text.Trim()) ||
                            string.IsNullOrEmpty(recipientNameTextBox.Text.Trim()) ||
                            string.IsNullOrEmpty(invoiceNumberTextBox.Text.Trim()))
                        {
                            MessageBox.Show("İşleme devam etmek için gerekli tüm alanları eksiksiz doldurunuz.",
                                            "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        //Kasayı seçmeden devam edilmek istenirse uyarı verir.
                        if (safeListComboBox.SelectedIndex == 0)
                        {
                            MessageBox.Show("Lütfen işleme devam etmeden önce ödeme yapılacak kasayı seçiniz.",
                                            "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            //Toplam fiyat değerini currentBalance değişkenine atar.
                            currentBalance = totalPriceTLLabel.Text;

                            //Fatura numarasını invoiceNumber değişkenine atar.
                            invoiceNumber = invoiceNumberTextBox.Text;

                            //DataGridView’deki her satır için döngü başlatır.
                            for (int i = 0; i < selectedProductData.Rows.Count; i++)
                            {
                                string productId = null;

                                //Her satırı row değişkenine atar.
                                DataGridViewRow row = selectedProductData.Rows[i];

                                //Seçilen ürünün id değerini alır.
                                productId = row.Cells["selectedProductId"].Value.ToString() ?? "";

                                //Ürünü ProductToList listesinden id’ye göre bulur.
                                Product? product = ProductToList.FirstOrDefault(p => p.ProductId == productId);

                                //Ürün hem null değilse hem de id varsa işlemi yapar.
                                if (productId != null && product != null)
                                {
                                    //Firebase’de güncelleme yapmak için anonim tip oluşturur.
                                    var productUpdate = new
                                    {
                                        Stock = product.Stock, //Stok bilgisini günceller.
                                    };

                                    //Firebase’de ilgili ürünün stok bilgisini günceller.
                                    await FireBaseService.client.UpdateAsync(
                                        $"users/{UserInformation.userId}/products/{productId}",
                                        productUpdate);
                                }
                                else
                                {
                                    //Herhangi bir hata durumunda genel hata mesajı gösterir.
                                    InfoMessages.Error();
                                    break;
                                }
                            }

                            //Fiş (makbuz) oluşturma kutusu işaretliyse doğrudan fişi oluşturur.
                            if (receiptCreateCheckBox.Checked == true)
                                CreatePdfReceipt();

                            //Fiş kutusu işaretli değilse kullanıcıya sorar.
                            else
                            {
                                DialogResult result = new DialogResult();
                                result = MessageBox.Show("Satış işlemi tamamlandı. Bu satış için fiş (makbuz) oluşturulsun mu?",
                                                         "İşlem Bekleniyor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                                //Eğer kullanıcı “Evet” derse fişi oluşturur.
                                if (result == DialogResult.Yes)
                                    CreatePdfReceipt();

                                //Eğer “Hayır” derse fiş oluşturmaz ve satış kayıtlarını günceller.
                                else if (result == DialogResult.No)
                                {
                                    //Seçilen ürünlerin satış miktarlarını güncellemek için döngü.
                                    for (int i = 0; i < selectedProductData.Rows.Count; i++)
                                    {
                                        string salesAmount = null;
                                        string productId = null;

                                        //Her satırı row değişkenine atar.
                                        DataGridViewRow row = selectedProductData.Rows[i];

                                        //Ürün ID ve satış miktarını alır.
                                        productId = row.Cells["selectedProductId"].Value.ToString() ?? "";
                                        salesAmount = row.Cells["selectedStock"].Value.ToString() ?? "";

                                        //Firebase’den mevcut ürün verisini çeker.
                                        await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products/{productId}");

                                        //Mevcut satış miktarını alır, yoksa 0 kabul eder.
                                        int oldSalesAmount = 0;
                                        if (FireBaseService.data != null && FireBaseService.data.ContainsKey("SalesAmount"))
                                        {
                                            oldSalesAmount = Convert.ToInt32(FireBaseService.data["SalesAmount"]);
                                        }

                                        //Sepetteki satış miktarını ekler.
                                        oldSalesAmount += int.Parse(salesAmount);

                                        //Yeni satış miktarını Firebase’de günceller.
                                        var salesAmountUpdate = new
                                        {
                                            SalesAmount = oldSalesAmount,
                                        };

                                        await FireBaseService.client.UpdateAsync(
                                            $"users/{UserInformation.userId}/products/{productId}",
                                            salesAmountUpdate);
                                    }

                                    //Kasadaki bakiyeyi kaydeder.
                                    balanceSaveSafe();

                                    //Tüm alanları sıfırlar.
                                    invoiceDescriptionTextBox.Text = "";
                                    sellerNameTextBox.Text = "";
                                    recipientNameTextBox.Text = "";
                                    invoiceNumberTextBox.Text = "";
                                    productsData.DataSource = null;
                                    selectedProductData.DataSource = null;
                                    stockTextBox.Text = "0";

                                    //Ana ekrandaki verileri yeniler.
                                        mainScreenForm.LoadBestSellingProduct();
                                        await mainScreenForm.LoadMonthlySalesChart();
                                        await mainScreenForm.LoadWeeklySalesChart();
                                        await mainScreenForm.LoadYearlySalesChart();

                                    //Toplam bakiyeyi günceller.
                                    totalBalanceUpdate();

                                    //Bilgi mesajı gösterir.
                                    InfoMessages.Information();

                                    //Ürün sayısı ve stok bilgilerini günceller.
                                    ProductAndStockCount();
                                    ProductAddToList();
                                    RefreshPage();
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                //Herhangi bir hata durumunda genel hata mesajı gösterir.
                InfoMessages.Error();
            }
        }
        private void generateInvoiceNumberButton_Click(object sender, EventArgs e)
        {
            //Fatura numarasını tutacak değişkeni tanımlar.
            string invoiceNumber = null;

            //Rastgele sayı üretmek için Random sınıfından bir nesne oluşturur.
            Random random = new Random();

            //7 haneli rastgele bir sayı oluşturmak için döngü başlatır.
            for (int i = 1; i <= 7; i++)
            {
                //0 ile 9 arasında rastgele bir sayı üretir.
                int number = random.Next(0, 9);

                //Üretilen sayıyı string’e çevirip invoiceNumber değişkenine ekler.
                invoiceNumber += number.ToString();
            }

            //invoiceNumber değişkeni boş değilse TextBox’a atar.
            if (invoiceNumber != null)
            {
                //Oluşturulan 7 haneli numarayı fatura numarası kutusuna yazar.
                invoiceNumberTextBox.Text = invoiceNumber;
            }
            else
            {
                //Herhangi bir hata olursa hata mesajı gösterir.
                InfoMessages.Error();
                return;
            }
        }
        private void addStockButton_Click(object sender, EventArgs e)
        {
            //Mevcut stok değerini alır ve tam sayıya çevirir.
            int oldStock = int.Parse(stockTextBox.Text);

            //Eğer stok 0 veya daha büyükse işlem yapılabilir.
            if (oldStock >= 0)
            {
                //Stok değerini 1 arttırır.
                oldStock++;

                //Yeni stok değerini tekrar textBox’a yazar.
                stockTextBox.Text = oldStock.ToString();
            }
        }
        private void deleteStockButton_Click(object sender, EventArgs e)
        {
            //Mevcut stok değerini alır ve tam sayıya çevirir.
            int oldStock = int.Parse(stockTextBox.Text);

            //Eğer stok değeri 0’dan büyükse işlem yapılabilir.
            if (oldStock > 0)
            {
                //Stok değerini 1 azaltır.
                oldStock--;

                //Yeni stok değerini tekrar textBox’a yazar.
                stockTextBox.Text = oldStock.ToString();
            }
        }
        private void receiptSettingsLabel_Click(object sender, EventArgs e)
        {
            ReceiptSettings receiptSettings = new ReceiptSettings();
            receiptSettings.Show();
        }
        private void newFastSaleScreenPageButton_Click(object sender, EventArgs e)
        {
            FastSaleScreen fastSaleScreen = new FastSaleScreen();
            fastSaleScreen.Show();
        }
        private void removeAllDataButton_Click(object sender, EventArgs e)
        {
            try
            {
                //selectedProductData DataGridView’inde satır sayısı 0’dan büyükse işlem yapılabilir.
                if (selectedProductData.Rows.Count > 0)
                {
                    //Sepette tutulan ürün listesini tamamen temizler.
                    SelectedProductToList.Clear();

                    //DataGridView’in veri kaynağını sıfırlar.
                    selectedProductData.DataSource = null;

                    //Temizlenmiş listeyi tekrar DataGridView’e atar (boş olarak yeniler).
                    selectedProductData.DataSource = SelectedProductToList;

                    //Stok TextBox’unu sıfırlar.
                    stockTextBox.Text = "0";

                    //Toplam fiyat veya bakiye hesaplamasını günceller.
                    totalBalanceUpdate();
                }
            }
            catch
            {
                //Herhangi bir hata durumunda genel hata mesajı gösterir.
                InfoMessages.Error();
            }
        }
        private async void removeSelectedDataButton_Click(object sender, EventArgs e)
        {
            try
            {
                //Önce internet bağlantısı kontrol edilir.
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                //Bağlantı varsa işlemlere devam edilir.
                if (isConnected)
                {
                    //DataGridView’de en az bir satır seçiliyse işlem yapılabilir.
                    if (selectedProductData.SelectedRows.Count > 0)
                    {
                        //Seçili olan satırın ürün id’sine göre listeden kaldırılacak ürünü bulur.
                        SelectedProduct? selectedRemove = SelectedProductToList.FirstOrDefault(
                            p => p.selectedProductId == selectedProductData.CurrentRow.Cells["selectedProductId"].Value.ToString()
                        );

                        //Eğer kaldırılacak ürün bulunduysa işlemlere devam eder.
                        if (selectedRemove != null)
                        {
                            //Seçilen ürünün id’sini alır.
                            string selectedId = selectedProductData.CurrentRow.Cells["selectedProductId"].Value.ToString() ?? "";

                            //Sepetteki seçili ürünü bulur.
                            SelectedProduct? selectedProduct = SelectedProductToList.FirstOrDefault(p => p.selectedProductId == selectedId);

                            //Tüm ürünler listesinden bu ürünü bulur.
                            Product? product = ProductToList.FirstOrDefault(p => p.ProductId == selectedId);

                            //Eğer hem seçili ürün hem de orijinal ürün varsa devam eder.
                            if (selectedProduct != null && product != null)
                            {
                                //Firebase üzerinden ürün verilerini çeker.
                                await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products");

                                //Veri geldiyse döngüyle tek tek kontrol eder.
                                if (FireBaseService.data != null)
                                {
                                    foreach (var item in FireBaseService.data)
                                    {
                                        //Seçilen ürün ID’si ile Firebase’deki ürün ID’si eşleşiyorsa,
                                        //Firebase’den gelen stok bilgisi ile ürün stokunu günceller.
                                        if (item.Key.ToString() == selectedId)
                                            product.Stock = item.Value.Stock;
                                    }
                                }
                            }

                            //Ürün listesini DataGridView üzerinde yeniler.
                            productsData.DataSource = null;
                            productsData.DataSource = ProductToList;
                            productsData.ClearSelection();

                            //Seçili ürünü sepetteki listeden kaldırır.
                            SelectedProductToList.Remove(selectedRemove);

                            //Sepet tablosunu (DataGridView) günceller.
                            selectedProductData.DataSource = null;
                            selectedProductData.DataSource = SelectedProductToList;
                            selectedProductData.ClearSelection();

                            //Stok değerini sıfırlar.
                            stockTextBox.Text = "0";

                            //Toplam tutarı yeniden hesaplar.
                            totalBalanceUpdate();
                        }
                    }
                    else
                    {
                        //Eğer kullanıcı herhangi bir ürün seçmeden silmeye çalışırsa uyarı verir.
                        MessageBox.Show("Lütfen silmek istediğiniz veriyi seçiniz.",
                                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            catch
            {
                //Herhangi bir hata oluşursa genel hata mesajı gösterilir.
                InfoMessages.Error();
            }
        }

        /*/ TextChanged Events /*/
        private void searchedProductBarcodeTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //Kullanıcının barkod kutusuna yazdığı değeri alır ve boşluklarını temizler.
                string barcode = searchedProductBarcodeTextBox.Text.Trim();

                //Barkod uzunluğu 13 karaktere ulaştığında işlem başlar.
                if (barcode.Length == 13)
                {
                    //Eğer bu barkoda sahip ürün zaten sepette varsa aynı ürünü tekrar eklememek için işlemi iptal eder.
                    if (SelectedProductToList.Any(p => p.selectedBarcode == barcode))
                    {
                        //Barkod kutusunu temizler ve çıkış yapar.
                        searchedProductBarcodeTextBox.Clear();
                        return;
                    }

                    //ProductToList listesinden barkodu eşleşen ürünü bulur.
                    var product = ProductToList.FirstOrDefault(p => p.Barcode == barcode);

                    //Eğer ürün bulunamazsa kullanıcıya uyarı verir.
                    if (product == null)
                    {
                        MessageBox.Show("Girdiğiniz barkod numarasına ait bir ürün bulunamadı. Lütfen barkodu kontrol ediniz.",
                                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        searchedProductBarcodeTextBox.Clear();
                        return;
                    }

                    //Ürün fiyatı ve KDV oranını DataGridView’in seçili satırından çeker.
                    double unitPrice = double.Parse(productsData.CurrentRow.Cells["SalesPrice"].Value.ToString() ?? "");
                    double vat = double.Parse(productsData.CurrentRow.Cells["VAT"].Value.ToString() ?? "");

                    //Genel toplamı hesaplar (KDV dahil fiyat).
                    double generalTotalBalance = unitPrice + ((unitPrice * vat) / 100);

                    //Fiyatları Türk Lirası formatına çevirir (örneğin 12,50).
                    string formattedGeneralTotalBalance = generalTotalBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                    string formattedUnitPrice = unitPrice.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                    //Ürün stok miktarını 1 azaltır (sepete eklendiği için).
                    product.Stock -= 1;

                    //Yeni bir SelectedProduct nesnesi oluşturur (sepete eklenecek ürün).
                    SelectedProduct newProduct = new SelectedProduct()
                    {
                        selectedBarcode = productsData.CurrentRow.Cells["Barcode"].Value.ToString() ?? "",
                        selectedBrand = productsData.CurrentRow.Cells["Brand"].Value.ToString() ?? "",
                        selectedCategory = productsData.CurrentRow.Cells["Category"].Value.ToString() ?? "",
                        selectedProductName = productsData.CurrentRow.Cells["ProductName"].Value.ToString() ?? "",
                        selectedProductId = productsData.CurrentRow.Cells["ProductId"].Value.ToString() ?? "",
                        selectedSalesPrice = unitPrice.ToString("N2", new System.Globalization.CultureInfo("tr-TR")),
                        selectedStock = 1, //Sepete 1 adet ürün ekleniyor.
                        selectedStockNumber = productsData.CurrentRow.Cells["StockNumber"].Value.ToString() ?? "",
                        selectedUnit = productsData.CurrentRow.Cells["Unit"].Value.ToString() ?? "",
                        selectedVat = double.Parse(productsData.CurrentRow.Cells["VAT"].Value.ToString() ?? ""),
                        selectedTotalBalance = formattedUnitPrice, //Ürün toplamı (KDV hariç)
                        selectedGeneralTotalBalance = formattedGeneralTotalBalance, //Ürün toplamı (KDV dahil)
                    };

                    //DataGridView’in sütunlarını otomatik oluşturmasını engeller.
                    selectedProductData.AutoGenerateColumns = false;

                    //Ana ürün listesini günceller.
                    productsData.DataSource = null;
                    productsData.DataSource = ProductToList;

                    //Yeni ürünü sepetteki listeye ekler.
                    SelectedProductToList.Add(newProduct);

                    //Sepet (DataGridView) tablosunu yeniler.
                    selectedProductData.DataSource = null;
                    selectedProductData.DataSource = SelectedProductToList;
                    selectedProductData.ClearSelection();

                    //Toplam fiyatı günceller.
                    totalBalanceUpdate();

                    //Barkod kutusunu temizleyip imleci tekrar oraya odaklar.
                    searchedProductBarcodeTextBox.Clear();
                    searchedProductBarcodeTextBox.Focus();
                }
            }
            catch
            {
                //Herhangi bir hata durumunda genel hata mesajı gösterir.
                InfoMessages.Error();
            }
        }
        private async void stockTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //Önce internet bağlantısını kontrol eder.
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                //Eğer bağlantı varsa işlemlere devam eder.
                if (isConnected)
                {
                    //Hiçbir satır seçilmemişse stok değeri sıfırlanır.
                    if (selectedProductData.SelectedRows.Count == 0)
                        stockTextBox.Text = "0";
                    else
                    {
                        //Stok kutusu boşsa otomatik olarak “0” değeri atanır.
                        if (string.IsNullOrEmpty(stockTextBox.Text))
                            stockTextBox.Text = "0";

                        //Bir satır seçiliyse işlemlere devam eder.
                        if (selectedProductData.SelectedRows.Count > 0)
                        {
                            //TextBox’taki stok değerini sayısal tipe dönüştürür.
                            int stock = int.Parse(stockTextBox.Text);

                            //Seçili ürünün ID’sini alır.
                            string selectedId = selectedProductData.CurrentRow.Cells["selectedProductId"].Value.ToString() ?? "";

                            //Sepetteki seçili ürünü bulur.
                            SelectedProduct? selectedProduct = SelectedProductToList.FirstOrDefault(p => p.selectedProductId == selectedId);

                            //Tüm ürün listesindeki (orijinal stok) ürünü bulur.
                            Product? product = ProductToList.FirstOrDefault(p => p.ProductId == selectedId);

                            //Eğer her iki ürün de varsa işlemlere devam eder.
                            if (selectedProduct != null && product != null)
                            {
                                //Ürünün birim fiyatı ve KDV oranını alır.
                                double unitPrice = double.Parse(selectedProduct.selectedSalesPrice);
                                double vat = selectedProduct.selectedVat;

                                //KDV dahil birim fiyat hesaplanır.
                                double newUnitPrice = unitPrice + ((unitPrice * vat) / 100);

                                //Toplam fiyat (KDV dahil ve hariç) hesaplanır.
                                double totalGeneralPrice = newUnitPrice * stock; //KDV dahil toplam
                                double totalBalance = unitPrice * stock; //KDV hariç toplam

                                //Fiyatlar Türk Lirası biçiminde formatlanır.
                                string formattedTotalGeneralPrice = totalGeneralPrice.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                                string formattedTotalBalance = totalBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                                //Hesaplanan değerler seçili ürün nesnesine aktarılır.
                                selectedProduct.selectedGeneralTotalBalance = formattedTotalGeneralPrice;
                                selectedProduct.selectedTotalBalance = formattedTotalBalance;
                                selectedProduct.selectedStock = stock;

                                //Firebase’den güncel ürün verilerini çeker.
                                await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products");

                                //Firebase’den veri geldiyse kontrol işlemleri yapılır.
                                if (FireBaseService.data != null)
                                {
                                    foreach (var item in FireBaseService.data)
                                    {
                                        //Firebase’deki ürün ID’si seçili ürünle eşleşirse kontrol yapılır.
                                        if (item.Key.ToString() == selectedId)
                                        {
                                            //Girilen stok, mevcut stoktan büyükse kullanıcıya uyarı verir.
                                            if (stock > int.Parse(item.Value.Stock.ToString()))
                                            {
                                                //Stok kutusunu maksimum stokla sınırlar.
                                                stockTextBox.Text = item.Value.Stock.ToString();
                                                MessageBox.Show("Seçilen ürünü ekleyebilmek için mevcut stok miktarı yetersizdir.",
                                                                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                                break;
                                            }
                                            else
                                                //Aksi halde ürün stok bilgisini günceller.
                                                product.Stock = item.Value.Stock - stock;
                                        }
                                    }
                                }

                                //DataGridView’leri yeniler (ekranda değişiklikleri yansıtmak için).
                                selectedProductData.DataSource = null;
                                productsData.DataSource = null;
                                selectedProductData.DataSource = SelectedProductToList;
                                productsData.DataSource = ProductToList;

                                //Toplam bakiye/fiyat güncellenir.
                                totalBalanceUpdate();
                            }
                        }
                    }
                }
            }
            catch
            {
                //Herhangi bir hata oluşursa genel hata mesajı gösterilir.
                InfoMessages.Error();
            }
        }
        private void searchedProductNameTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //Ürün arama timer'ını durdurur (gereksiz tekrar aramaları engellemek için)
                productSearchTimer.Stop();

                //Ürün DataGridView'ini temizler
                productsData.DataSource = null;
                productsData.Rows.Clear();

                //Arama kutusu boş ise tüm ürün listesini DataGridView'e yükler
                if (string.IsNullOrEmpty(searchedProductNameTextBox.Text.Trim().ToLower()))
                    productsData.DataSource = ProductToList;
                else
                {
                    //Arama kutusundaki metni ProductToList içinde arar (büyük küçük harf duyarsız)
                    var filter = ProductToList.Where(p => p.ProductName.ToLower().Contains(searchedProductNameTextBox.Text.Trim().ToLower()));

                    //Eğer filtre sonucu null değilse, eşleşen ürünleri DataGridView'e ekler
                    if (filter != null)
                    {
                        foreach (var item in filter)
                        {
                            productsData.Rows.Add
                            (
                                item.ProductId,       //Ürün ID
                                item.Barcode,         //Barkod numarası
                                item.ProductName,     //Ürün adı
                                item.StockNumber,     //Stok numarası
                                item.Category,        //Kategori
                                item.SalesPrice,      //Satış fiyatı
                                item.Brand,           //Marka
                                item.Unit,            //Birim
                                item.Vat,             //KDV oranı
                                item.Stock            //Mevcut stok
                            );
                        }
                    }
                }
            }
            catch
            {
                //Hata oluşursa genel hata mesajı gösterir
                InfoMessages.Error();
            }
        }

        /*/ CellClick Events /*/
        private void selectedProductData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //Eğer seçili bir satır varsa
                if (selectedProductData.SelectedRows.Count > 0)
                {
                    //Seçilen ürünün stock (adet) değerini alır
                    int stock = int.Parse(selectedProductData.CurrentRow.Cells["selectedStock"].Value.ToString() ?? "");

                    //Stock değerini stockTextBox içine yazar, böylece kullanıcı görebilir ve değiştirebilir
                    stockTextBox.Text = stock.ToString();
                }
            }
            catch
            {
                //Herhangi bir hata olursa kullanıcıya mesaj gösterir
                InfoMessages.Error();
            }
        }
        private void productsData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectedProductAddToList();
        }

        /*/ Tick Events /*/
        private void productSearchTimer_Tick(object sender, EventArgs e)
        {
            productSearchTimer.Start();
        }

        /*/ KeyPress Events /*/
        private void searchedProductBarcodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void stockTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void invoiceNumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        /*/ Methods /*/
        public async void LoadListDataGrid(string userId, DataGridView dataGridView)
        {
            try
            {
                //İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    //Ürün DataGridView'indeki seçili satırları temizler
                    productsData.ClearSelection();

                    //Firebase'den kullanıcının ürün verilerini çeker
                    await FireBaseService.LoadDataAsync($"users/{userId}/products");

                    //DataGridView'i temizler
                    dataGridView.Rows.Clear();

                    //Eğer Firebase'den veri geldiyse, her bir ürünü DataGridView'e ekler
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            dataGridView.Rows.Add(
                                item.Key,                //Ürün ID
                                item.Value["Barcode"],   //Barkod
                                item.Value["Name"],      //Ürün adı
                                item.Value["StockNumber"], //Stok numarası
                                item.Value["Category"],  //Kategori
                                item.Value["SalesPrice"],//Satış fiyatı
                                item.Value["Brand"],     //Marka
                                item.Value["Unit"],      //Birim
                                item.Value["VAT"],       //KDV oranı
                                item.Value["Stock"]      //Mevcut stok
                            );
                        }
                    }
                }
            }
            catch
            {
                //Hata olursa kullanıcıya mesaj gösterir
                InfoMessages.Error();
            }
        }

        string name;        // Kasanın adı, işlem kaydı için kullanılacak
        string description; // İşlem açıklaması
        string balance;     // İşlem bakiyesi
        string safeId = null; // Seçilen kasanın ID'si

        // Kasa bakiyesini güncelle ve işlem kaydı ekle
        private async void balanceSaveSafe()
        {
            try
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync(); // İnternet var mı kontrol et
                if (isConnected)
                {
                    double current = double.Parse(currentBalance); // İşlemde kullanılacak miktar
                    double oldBalance = 0.00;
                    double newBalance = 0.00;

                    // Seçilen kasanın mevcut bakiyesini al
                    FirebaseResponse safeResponse = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/safes/{safeId}");
                    dynamic safeData = JsonConvert.DeserializeObject<dynamic>(safeResponse.Body);
                    oldBalance = double.Parse(safeData.Balance.ToString());

                    // Yeni bakiye = eski bakiye + işlem bakiyesi
                    newBalance = oldBalance + current;

                    // Tüm kasaları güncel olarak yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                    if (safeId != null)
                    {
                        // Seçilen kasayı bul ve bilgileri al
                        foreach (var item in FireBaseService.data)
                        {
                            if (item.Value["Name"].ToString() == safeListComboBox.SelectedItem?.ToString())
                            {
                                name = item.Value.Name;
                                safeId = item.Key;
                            }
                        }

                        // Kasa bakiyesini güncelle
                        var safeUpdate = new { Balance = newBalance };

                        // Kasa hareketi için kayıt oluştur
                        var safeTransactionAdd = new
                        {
                            Name = name,
                            Balance = currentBalance,
                            BalanceDescription = $"Ürün Satışı - Fatura No: {invoiceNumber}",
                            Transaction = "Kasa Girişi",
                            Time = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss", new System.Globalization.CultureInfo("tr-TR")),
                        };

                        string safeTransactionId = Guid.NewGuid().ToString();

                        // Firebase'de güncelle ve kayıt ekle
                        await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/safes/{safeId}", safeUpdate);
                        await FireBaseService.client.SetAsync($"users/{UserInformation.userId}/safeTransaction/{safeTransactionId}", safeTransactionAdd);
                    }
                    else
                    {
                        InfoMessages.Error(); // Kasa seçilmemişse hata ver
                    }
                }
            }
            catch
            {
                InfoMessages.Error(); // Her türlü hata durumunda göster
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

        string currentBalance = null; // İşlemde kullanılacak güncel bakiye
        string invoiceNumber = null;   // Fatura numarası

        // Seçilen ürünlere göre PDF fatura oluşturma ve satış verilerini güncelleme
        private async void CreatePdfReceipt()
        {
            try
            {
                bool isConnected = await NetworkConnection.IsConnectedAsync(); // İnternet bağlantısı kontrolü
                if (isConnected)
                {
                    // Satılan ürünlerin satış miktarını Firebase üzerinde güncelle
                    for (int i = 0; i < selectedProductData.Rows.Count; i++)
                    {
                        string salesAmount = null;
                        string productId = null;
                        DataGridViewRow row = selectedProductData.Rows[i];
                        productId = row.Cells["selectedProductId"].Value.ToString() ?? "";
                        salesAmount = row.Cells["selectedStock"].Value.ToString() ?? "";

                        // Ürünün mevcut satış miktarını al
                        FirebaseResponse getResponse = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/products/{productId}");
                        string getJson = getResponse.Body;
                        var getData = JsonConvert.DeserializeObject<dynamic>(getJson);
                        int oldSalesAmount = int.Parse(getData.SalesAmount.ToString());
                        oldSalesAmount += int.Parse(salesAmount); // Yeni satış miktarını ekle

                        // Firebase'de güncelle
                        var salesAmountUpdate = new { SalesAmount = oldSalesAmount };
                        await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/products/{productId}", salesAmountUpdate);
                    }

                        mainScreenForm.LoadBestSellingProduct(); // En çok satılan ürünleri güncelle

                    // Fatura bilgilerini al
                    string totalPrice = totalPriceTLLabel.Text;
                    string invoiceDescription = invoiceDescriptionTextBox.Text;
                    string invoiceDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                    string sellerName = sellerNameTextBox.Text;
                    string recipientName = recipientNameTextBox.Text;
                    string invoiceNumber = invoiceNumberTextBox.Text;
                    string companyName = null;

                    var companyData = await GetCompanyDataAsync();

                    if(companyData != null)
                        companyName = companyData.Name;

                    if (companyName == null)
                        companyName = "CompanyName";

                    if (string.IsNullOrEmpty(companyName))
                        companyName = "CompanyName";

                    // PDF dosya yolu ve font ayarı
                    // 1. Belgeler klasörünün ana yolunu al
                    string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                    // 2. Belgeler klasörü içinde oluşturulacak alt klasörün yolunu belirle
                    string subFolderName = "Bilgi Fisleri";
                    string targetFolderPath = Path.Combine(documentsPath, subFolderName);

                    // 3. Klasörün varlığını kontrol et ve yoksa oluştur
                    // Bu adım, klasörün ilk kez çalıştırıldığında mevcut olmasını garanti eder.
                    if (!Directory.Exists(targetFolderPath))
                    {
                        Directory.CreateDirectory(targetFolderPath);
                    }

                    // 4. Dosya adını ve tam dosya yolunu oluştur
                    string fileName = $"Fatura Bilgi Fişi - {invoiceNumber}.pdf";
                    string filePath = Path.Combine(targetFolderPath, fileName);
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");

                    // PDF oluşturma
                    using (PdfWriter writer = new PdfWriter(filePath))
                    {
                        using (PdfDocument pdf = new PdfDocument(writer))
                        {
                            iText.Layout.Document document = new iText.Layout.Document(pdf);
                            PdfFont font = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
                            document.SetFont(font);

                            // Başlık ekle
                            iText.Layout.Element.Paragraph title = new iText.Layout.Element.Paragraph("Fatura Bilgi Fişi")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(20)
                                .SetMarginBottom(10);
                            document.Add(title);
                            document.Add(new iText.Layout.Element.Paragraph("\n"));

                            // Fatura bilgilerini tabloyla ekle
                            Table infoTable = new Table(2).UseAllAvailableWidth().SetFontSize(12);
                            infoTable.AddCell(new Cell().Add(new iText.Layout.Element.Paragraph($"Fatura No.: {invoiceNumber}")).SetBorder(Border.NO_BORDER));
                            infoTable.AddCell(new Cell().Add(new iText.Layout.Element.Paragraph($"Fatura Kesim Tarihi: {invoiceDate}")).SetTextAlignment(TextAlignment.RIGHT).SetBorder(Border.NO_BORDER));
                            document.Add(infoTable);

                            // Satıcı, alıcı ve açıklama
                            document.Add(new iText.Layout.Element.Paragraph($"Satıcı Adı: {sellerName}").SetFontSize(12));
                            document.Add(new iText.Layout.Element.Paragraph($"Alıcı Adı: {recipientName}").SetFontSize(12));
                            document.Add(new iText.Layout.Element.Paragraph($"Açıklama: {invoiceDescription}").SetFontSize(12));

                            document.Add(new iText.Layout.Element.Paragraph("\n"));

                            // Ürün tablosu oluştur
                            Table table = new Table(new float[] { 4, 2, 2, 2 }).UseAllAvailableWidth();
                            table.SetMarginBottom(10);

                            table.AddHeaderCell(new Cell().Add(new iText.Layout.Element.Paragraph("Ürün Adı").SetBackgroundColor(new DeviceRgb(200, 200, 200))));
                            table.AddHeaderCell(new Cell().Add(new iText.Layout.Element.Paragraph("Birim Fiyat").SetBackgroundColor(new DeviceRgb(200, 200, 200))));
                            table.AddHeaderCell(new Cell().Add(new iText.Layout.Element.Paragraph("Miktar").SetBackgroundColor(new DeviceRgb(200, 200, 200))));
                            table.AddHeaderCell(new Cell().Add(new iText.Layout.Element.Paragraph("Toplam").SetBackgroundColor(new DeviceRgb(200, 200, 200))));

                            // Ürünleri tabloya ekle
                            foreach (DataGridViewRow row in selectedProductData.Rows)
                            {
                                if (row.Cells["selectedProductName"].Value != null)
                                {
                                    table.AddCell(new iText.Layout.Element.Paragraph(row.Cells["selectedProductName"].Value.ToString()));
                                    table.AddCell(new iText.Layout.Element.Paragraph(row.Cells["selectedSalesPrice"].Value.ToString()));
                                    table.AddCell(new iText.Layout.Element.Paragraph(row.Cells["selectedStock"].Value.ToString()));
                                    table.AddCell(new iText.Layout.Element.Paragraph(row.Cells["selectedGeneralTotalBalance"].Value.ToString()));
                                }
                            }

                            // Boş satır ekle ve toplam fiyatı yaz
                            table.AddCell(new Cell().SetBorder(Border.NO_BORDER));
                            table.AddCell(new Cell().SetBorder(Border.NO_BORDER));
                            table.AddCell(new Cell().SetBorder(Border.NO_BORDER));
                            table.AddCell(new Cell().SetBorder(Border.NO_BORDER));

                            table.AddCell(new iText.Layout.Element.Paragraph("Genel Toplam (KDV Dahil)").SetBorder(Border.NO_BORDER));
                            table.AddCell(new Cell().SetBorder(Border.NO_BORDER));
                            table.AddCell(new Cell().SetBorder(Border.NO_BORDER));
                            table.AddCell(new iText.Layout.Element.Paragraph(totalPrice).SetBorder(Border.NO_BORDER));
                            document.Add(table);

                            document.Add(new iText.Layout.Element.Paragraph("\n"));

                            // Telif hakkı metni
                            document.Add(new iText.Layout.Element.Paragraph($"©{DateTime.Now.ToString("yyyy")} {companyName} Tüm Hakları Saklıdır.")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(10)
                                .SetMarginTop(20));

                            document.Close();
                        }
                    }

                    // Kasa bakiyesini güncelle
                    balanceSaveSafe();

                    // Formu temizle ve sayfayı yenile
                    invoiceDescriptionTextBox.Text = "";
                    sellerNameTextBox.Text = "";
                    recipientNameTextBox.Text = "";
                    invoiceNumberTextBox.Text = "";
                    productsData.DataSource = null;
                    selectedProductData.DataSource = null;
                    stockTextBox.Text = "0";

                        mainScreenForm.LoadBestSellingProduct();
                        await mainScreenForm.LoadMonthlySalesChart();
                        await mainScreenForm.LoadWeeklySalesChart();
                        await mainScreenForm.LoadYearlySalesChart();

                    totalBalanceUpdate(); // Toplam bakiyeyi güncelle
                    ProductAndStockCount(); // Ürün ve stok sayısını güncelle
                    ProductAddToList(); // Ürünleri listeye ekle
                    MessageBox.Show("Fiş başarıyla oluşturuldu ve PDF dosyası olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshPage(); // Sayfayı yenile
                }
            }
            catch
            {
                InfoMessages.Error(); // Hata durumunda göster
            }
        }
        private void RefreshPage()
        {
            this.Hide();
            FastSaleScreen newForm = new FastSaleScreen();
            newForm.Show();
            this.Close();
        }
        private async void LoadSafeData()
        {
            try
            {
                // Firebase'den kullanıcının kasalarını yükle
                await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                // Eğer veri geldiyse combobox'a kasaları ekle
                if (FireBaseService.data != null)
                {
                    foreach (var item in FireBaseService.data)
                        safeListComboBox.Items.Add(item.Value.Name);
                }
            }
            catch
            {
                // Hata durumunda bilgi mesajı göster
                InfoMessages.Error();
            }
        }
        private void totalBalanceUpdate()
        {
            try
            {
                double totalBalanceLabel = 0.00;

                // DataGridView'deki her bir satır için:
                // 'selectedGeneralTotalBalance' hücresindeki değeri alıp toplam bakiyeye ekliyoruz.
                for (int i = 0; i < selectedProductData.Rows.Count; i++)
                {
                    DataGridViewRow row = selectedProductData.Rows[i];
                    // Hücre boş olursa boş string yerine 0 alıyoruz
                    totalBalanceLabel += double.Parse(row.Cells["selectedGeneralTotalBalance"].Value.ToString() ?? "0");
                }

                // TL cinsinden toplam bakiyeyi label'a yaz
                totalPriceTLLabel.Text = totalBalanceLabel.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                // Döviz kurlarını TCMB'nin XML servisinden çekiyoruz
                string url = "https://www.tcmb.gov.tr/kurlar/today.xml";
                var xmlDoc = new XmlDocument();
                xmlDoc.Load(url);

                // USD ve EUR satış kurlarını çek
                double usdRate = double.Parse(xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteSelling").InnerXml, CultureInfo.InvariantCulture);
                double eurRate = double.Parse(xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteSelling").InnerXml, CultureInfo.InvariantCulture);

                // TL cinsinden toplamı döviz kurlarına bölerek USD ve EUR olarak hesapla ve label'lara yaz
                totalPriceUSDLabel.Text = (totalBalanceLabel / usdRate).ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                totalPriceEURLabel.Text = (totalBalanceLabel / eurRate).ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }
        public async void ProductAndStockCount()
        {
            try
            {
                // İnternet bağlantısı var mı kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcının ürün verilerini Firebase'den yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products");

                    if (FireBaseService.data != null)
                    {
                        // Eğer ürün yoksa label'ı 0 yap, varsa ürün sayısını label'a yaz
                        if (FireBaseService.data.Count == 0)
                            mainScreenForm.productCountLabel.Text = "0";
                        else
                            mainScreenForm.productCountLabel.Text = FireBaseService.data.Count.ToString();

                        int total = 0;

                        // Her ürünün stok değerini al ve toplam stoka ekle
                        foreach (var item in FireBaseService.data)
                            total += int.Parse(item.Value.Stock.ToString());

                        // Toplam stok miktarını label'a yaz
                        mainScreenForm.TotalStockLabel.Text = total.ToString();

                        // Günlük satışları güncelle
                        mainScreenForm.TodaySalesUpdate();
                    }
                }
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }
        private void SelectedProductAddToList()
        {
            try
            {
                // Eğer ürün tablosunda seçili bir satır varsa
                if (productsData.SelectedRows.Count > 0)
                {
                    // Aynı barkoda sahip ürün zaten eklenmişse tekrar ekleme
                    if (SelectedProductToList.Any(p => p.selectedBarcode == productsData.CurrentRow.Cells["Barcode"].Value.ToString()))
                        return;
                    else
                    {
                        // Ürünün stok miktarı 0'dan büyükse devam et
                        if (int.Parse(productsData.CurrentRow.Cells["Stock"].Value.ToString() ?? "") > 0)
                        {
                            // Product listesinde seçilen ürünün detaylarını bul
                            Product? product = ProductToList.FirstOrDefault(p => p.ProductId == productsData.CurrentRow.Cells["ProductId"].Value.ToString());
                            if (product != null)
                            {
                                // Ürünün birim fiyat ve KDV hesaplama
                                double unitPrice = double.Parse(productsData.CurrentRow.Cells["SalesPrice"].Value.ToString() ?? "");
                                double vat = double.Parse(productsData.CurrentRow.Cells["VAT"].Value.ToString() ?? "");
                                double generalTotalBalance = unitPrice + ((unitPrice * vat) / 100);

                                // Formatlı stringler (TL biçiminde)
                                string formattedGeneralTotalBalance = generalTotalBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                                string formattedUnitPrice = unitPrice.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                                // Stoktan 1 ürün düş
                                product.Stock -= 1;

                                // SelectedProduct nesnesi oluştur ve gerekli bilgileri ata
                                SelectedProduct newProduct = new SelectedProduct()
                                {
                                    selectedBarcode = productsData.CurrentRow.Cells["Barcode"].Value.ToString() ?? "",
                                    selectedBrand = productsData.CurrentRow.Cells["Brand"].Value.ToString() ?? "",
                                    selectedCategory = productsData.CurrentRow.Cells["Category"].Value.ToString() ?? "",
                                    selectedProductName = productsData.CurrentRow.Cells["ProductName"].Value.ToString() ?? "",
                                    selectedProductId = productsData.CurrentRow.Cells["ProductId"].Value.ToString() ?? "",
                                    selectedSalesPrice = formattedUnitPrice,
                                    selectedStock = 1,
                                    selectedStockNumber = productsData.CurrentRow.Cells["StockNumber"].Value.ToString() ?? "",
                                    selectedUnit = productsData.CurrentRow.Cells["Unit"].Value.ToString() ?? "",
                                    selectedVat = vat,
                                    selectedTotalBalance = formattedUnitPrice,
                                    selectedGeneralTotalBalance = formattedGeneralTotalBalance,
                                };

                                // DataGridView ve listeleri güncelle
                                selectedProductData.AutoGenerateColumns = false;
                                productsData.DataSource = null;
                                productsData.DataSource = ProductToList;

                                SelectedProductToList.Add(newProduct);
                                selectedProductData.DataSource = null;
                                selectedProductData.DataSource = SelectedProductToList;
                                selectedProductData.ClearSelection();

                                // Toplam bakiye ve döviz değerlerini güncelle
                                totalBalanceUpdate();
                            }
                        }
                        else
                        {
                            // Stok yetersizse uyarı göster
                            MessageBox.Show("Stok yetersiz. Seçilen ürünü ekleyebilmek için lütfen stok miktarını kontrol ediniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
            }
            catch
            {
                // Hata durumunda genel hata mesajı göster
                InfoMessages.Error();
            }
        }
        private async void ProductAddToList()
        {
            try
            {
                // İnternet bağlantısı var mı kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Önce mevcut ürün listesini temizle
                    ProductToList.Clear();

                    // Kullanıcının ürünlerini Firebase'den çek
                    FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/products");
                    string json = response.Body;

                    // JSON verisini Dictionary olarak deserialize et
                    var data = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);

                    if (data != null)
                    {
                        // Her bir ürün için Product nesnesi oluştur ve listeye ekle
                        foreach (var item in data)
                        {
                            // Ürün birim fiyatını al ve TL formatına çevir
                            double unitPrice = double.Parse(item.Value["SalesPrice"].ToString());
                            string formattedUnitPrice = unitPrice.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                            // Ürün nesnesini doldur
                            Product dataLoad = new Product()
                            {
                                Barcode = item.Value["Barcode"],
                                Brand = item.Value["Brand"],
                                Category = item.Value["Category"],
                                ProductName = item.Value["Name"],
                                ProductId = item.Key,
                                SalesPrice = formattedUnitPrice,
                                Stock = item.Value["Stock"],
                                StockNumber = item.Value["StockNumber"],
                                Unit = item.Value["Unit"],
                                Vat = item.Value["VAT"],
                            };

                            // Listeye ekle
                            ProductToList.Add(dataLoad);
                        }

                        // DataGridView'i güncelle
                        productsData.AutoGenerateColumns = false;
                        productsData.DataSource = null;
                        productsData.DataSource = ProductToList;
                        productsData.ClearSelection();
                    }
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya mesaj göster
                InfoMessages.Error();
            }
        }
    }
}
