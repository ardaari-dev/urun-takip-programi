using Guna.Charts.WinForms;
using System.Data;
using System.Xml;

namespace UrunTakipProgrami
{
    public partial class MainScreen : Form
    {

        // 🌟 1. Statik referansı tutacak değişken
        private static MainScreen _instance;

        // 🌟 2. Statik erişim özelliği (Public Singleton)
        public static MainScreen Instance
        {
            get
            {
                // Eğer form hiç oluşturulmadıysa (bu ana formda pek olmaz ama sağlamlık için)
                if (_instance == null)
                {
                    _instance = new MainScreen();
                }
                return _instance;
            }
        }
        public MainScreen()
        {
            InitializeComponent();
            _instance = this;
        }

        /*/ Click Event /*/
        private void fastSaleScreenButton_Click(object sender, EventArgs e)
        {
            FastSaleScreen fastSaleScreen = new FastSaleScreen();
            fastSaleScreen.mainScreenForm = this;
            fastSaleScreen.Show();
        }
        private void stockScreenButton_Click(object sender, EventArgs e)
        {
            StockScreen stockScreen = new StockScreen();
            stockScreen.mainScreenForm = this;
            stockScreen.Show();
        }
        private void safeScreenButton_Click(object sender, EventArgs e)
        {
            SafeScreen safeScreen = new SafeScreen();
            safeScreen.mainScreenForm = this;
            safeScreen.Show();
        }
        private void settingsScreenButton_Click(object sender, EventArgs e)
        {
            SettingsScreen settingsScreen = new SettingsScreen();
            settingsScreen.Show();
        }
        private void logOutButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Kullanıcının "Beni Hatırla" seçeneğini kapatır
                Properties.Settings.Default.RememberMe = false;

                // Kullanıcının oturum bilgilerini temizler
                Properties.Settings.Default.UserId = "";
                Properties.Settings.Default.RefreshToken = "";

                // Ayarlardaki değişiklikleri kaydeder
                Properties.Settings.Default.Save();

                // Uygulama içinde tutulan kullanıcı bilgilerini sıfırlar
                UserInformation.userId = "";
                UserInformation.idToken = "";

                // Uygulamayı yeniden başlatarak çıkış işlemini tamamlar
                Application.Restart();
            }
            catch (Exception)
            {
                // Eğer işlem sırasında hata oluşursa, hata mesajını gösterir
                InfoMessages.Error();
            }
        }
        private void calculatorScreenButton_Click(object sender, EventArgs e)
        {
            CalculatorScreen calculatorScreen = new CalculatorScreen();
            calculatorScreen.Show();
        }

        /*/ KeyDown Event /*/
        private void MainScreen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                FastSaleScreen fastSaleScreen = new FastSaleScreen();
                fastSaleScreen.mainScreenForm = this;
                fastSaleScreen.Show();
            }
            else if (e.KeyCode == Keys.F2)
            {
                StockScreen stockScreen = new StockScreen();
                stockScreen.mainScreenForm = this;
                stockScreen.Show();
            }
            else if (e.KeyCode == Keys.F3)
            {
                SafeScreen safeScreen = new SafeScreen();
                safeScreen.mainScreenForm = this;
                safeScreen.Show();
            }
            else if (e.KeyCode == Keys.F4)
            {
                SettingsScreen settingsScreen = new SettingsScreen();
                settingsScreen.Show();
            }
            else if (e.KeyCode == Keys.F5)
            {
                CalculatorScreen calculatorScreen = new CalculatorScreen();
                calculatorScreen.Show();
            }
        }

        /*/ Load Event /*/
        private async void MainScreen_Load(object sender, EventArgs e)
        {
            try
            {
                // Ağ bağlantısını kontrol eder (internet veya sunucu bağlantısı)
                await NetworkConnection.checkControl();
                await LicenseControl.checkControl();

                // Stok ve ürün sayısını günceller
                StockAndProductCount();

                // Günlük satış bilgilerini günceller
                TodaySalesUpdate();

                // Gece yarısı çalışacak planlanmış görevleri ayarlar
                ScheduleMidnightJob();

                // En çok satan ürünü yükler
                LoadBestSellingProduct();

                // Döviz kuru seçim kutusunun varsayılan değerini ayarlar (ilk seçenek)
                currencyComboBox.SelectedIndex = 0;

                // TCMB'den güncel döviz kurlarını almak için XML veri bağlantısı kurulur
                string url = "https://www.tcmb.gov.tr/kurlar/today.xml";
                var xmlDoc = new XmlDocument();

                // XML verisini belirtilen URL'den yükler
                xmlDoc.Load(url);

                // XML belgesi başarıyla yüklendiyse, USD döviz satış ve alış fiyatlarını ekrana yazar
                if (xmlDoc != null)
                {
                    // USD satış kuru
                    currencySalePriceLabel.Text = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteSelling").InnerXml;

                    // USD alış kuru
                    currencyPurchasePriceLabel.Text = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteBuying").InnerXml;
                }

                // Haftalık satış grafiğini yükler
                await LoadWeeklySalesChart();

                // Aylık satış grafiğini yükler
                await LoadMonthlySalesChart();

                // Yıllık satış grafiğini yükler
                await LoadYearlySalesChart();
            }
            catch
            {
                // Herhangi bir hata oluştuğunda kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }


        /*/ SelectedIndexChanged Event /*/
        private void currencyComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Yeni bir XML dökümanı nesnesi oluşturur
                var xmlDoc = new XmlDocument();

                // TCMB'den günlük döviz kurlarını içeren XML verisini yükler
                xmlDoc.Load("https://www.tcmb.gov.tr/kurlar/today.xml");

                // Eğer XML dökümanı yüklenemediyse metottan çıkar
                if (xmlDoc == null)
                    return;

                // Kullanıcının comboBox üzerinden seçtiği döviz birimini alır
                string selected = currencyComboBox.SelectedItem?.ToString() ?? "";

                // Seçilen döviz adına göre uygun döviz kodunu belirler
                string code = selected switch
                {
                    "ABD Doları (USD)" => "USD",
                    "Euro (EUR)" => "EUR",
                    "İngiliz Sterlini (GBP)" => "GBP",
                    "İsviçre Frangı (CHF)" => "CHF",
                    "Japon Yeni (JPY)" => "JPY"
                };

                // Seçilen dövizin satış fiyatını XML'den alıp ekrana yazar
                currencySalePriceLabel.Text = xmlDoc.SelectSingleNode($"Tarih_Date/Currency[@Kod='{code}']/BanknoteSelling").InnerXml;

                // Seçilen dövizin alış fiyatını XML'den alıp ekrana yazar
                currencyPurchasePriceLabel.Text = xmlDoc.SelectSingleNode($"Tarih_Date/Currency[@Kod='{code}']/BanknoteBuying").InnerXml;
            }
            catch
            {
                // Herhangi bir hata oluştuğunda kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }


        /*/ Methods /*/
        public async void StockAndProductCount()
        {
            try
            {
                // İnternet bağlantısının olup olmadığını kontrol eder
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Firebase'den kullanıcıya ait ürün verilerini asenkron olarak çeker
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products");

                    // Ürün sayısı ve toplam stok etiketlerini başlangıçta sıfırlar
                    productCountLabel.Text = "0";
                    TotalStockLabel.Text = "0";

                    // Firebase'den gelen veri boş değilse ve ürün varsa
                    if (FireBaseService.data != null && FireBaseService.data.Count > 0)
                    {
                        // Ürün sayısını label üzerinde gösterir
                        productCountLabel.Text = FireBaseService.data.Count.ToString();

                        int totalStock = 0; // Toplam stok miktarını tutacak değişken

                        // Her ürünün stok miktarını toplayarak toplam stok değerini hesaplar
                        foreach (var item in FireBaseService.data)
                        {
                            int stockAmount = 0;

                            // Ürünün "Stock" alanındaki değeri string olarak alır
                            string stockString = item.Value["Stock"]?.ToString() ?? "";

                            // Eğer stok değeri boş değilse, sayıya dönüştürür
                            if (!string.IsNullOrEmpty(stockString))
                            {
                                int.TryParse(stockString, out stockAmount);
                            }

                            // Stok miktarını toplam stoğa ekler
                            totalStock += stockAmount;
                        }

                        // Hesaplanan toplam stok miktarını label üzerinde gösterir
                        TotalStockLabel.Text = totalStock.ToString();
                    }
                }
            }
            catch
            {
                // Herhangi bir hata oluşursa kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }
        public async void TodaySalesUpdate()
        {
            try
            {
                // İnternet bağlantısının olup olmadığını kontrol eder
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Günlük satış tutarını tutacak değişken
                    string todaySalePrice = null;

                    // Günün toplam satış miktarını hesaplamak için başlangıç değeri
                    double balanceValue = 0.00;

                    // Bugünün tarihini Türkçe formatta alır (örnek: "04 Kasım 2025")
                    string todayDate = DateTime.Now.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));

                    // Firebase'den kullanıcının kasa işlemlerini (safeTransaction) yükler
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safeTransaction");

                    // Eğer Firebase'den veri geldiyse
                    if (FireBaseService.data != null)
                    {
                        // Her bir kasa işlemini sırayla kontrol eder
                        foreach (var item in FireBaseService.data)
                        {
                            // Kasa açıklamasını ve tarih bilgisini alır
                            string safeDataDescription = item.Value.BalanceDescription;
                            string safeDataDate = item.Value.Time;

                            // Tarih bilgisi boş değilse
                            if (safeDataDate != null)
                            {
                                // Eğer işlem tarihi bugünün tarihiyle eşleşiyorsa
                                if (safeDataDate.Contains(todayDate))
                                {
                                    // İşlem bir ürün satışı ise ("Ürün Satışı - Fatura No:" ifadesi içeriyorsa)
                                    if (safeDataDescription.Contains("Ürün Satışı - Fatura No:"))
                                    {
                                        // Satış tutarını alır
                                        todaySalePrice = item.Value.Balance;

                                        // Satış tutarı null değilse, double’a çevirip toplam değere ekler
                                        if (todaySalePrice != null)
                                            balanceValue += double.Parse(todaySalePrice.ToString());
                                    }
                                }
                            }
                        }

                        // Toplam satış tutarını TL formatında biçimlendirir (örnek: ₺1.234,50)
                        string formattedBalanceValue = balanceValue.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                        // Hesaplanan bugünkü satış tutarını ekranda gösterir
                        todaySalesLabel.Text = $"₺{formattedBalanceValue}";
                    }
                    if (todaySalesLabel.Text == "-")
                        todaySalesLabel.Text = "₺0,00";
                }
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }

        private async void ScheduleMidnightJob()
        {
            try
            {
                // Şu anki tarih ve saat bilgisini alır
                DateTime now = DateTime.Now;

                // Bir sonraki gece yarısının (00:00) tarihini hesaplar
                DateTime nextMidnight = now.Date.AddDays(1);

                // Şu an ile gece yarısı arasındaki zamanı hesaplar
                TimeSpan waitTime = nextMidnight - now;

                // Gece yarısına kadar bekler (uygulama donmadan asenkron şekilde)
                await Task.Delay(waitTime);

                // Gece yarısında günlük satış bilgisini günceller
                TodaySalesUpdate();

                // Görevi yeniden planlayarak ertesi gün için de aynı işlemi yapar
                ScheduleMidnightJob();
            }
            catch
            {
                // Herhangi bir hata oluşursa kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }

        public async void LoadBestSellingProduct()
        {
            try
            {
                // İnternet bağlantısını kontrol eder
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Firebase'den kullanıcıya ait ürün verilerini çeker
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products");

                    // Varsayılan olarak en çok satan ürün label’ını "-" yapar
                    bestSellingLabel.Text = "-";

                    // Eğer veri yoksa veya ürün listesi boşsa metottan çıkar
                    if (FireBaseService.data == null || FireBaseService.data?.Count == 0)
                        return;

                    // En çok satan ürünün adını ve satış miktarını tutacak değişkenler
                    string topProductName = null;
                    int topProductSales = -1; // Başlangıçta -1 vererek kıyaslamada kolaylık sağlar

                    // Her ürün üzerinde döngüyle gezerek satış miktarlarını karşılaştırır
                    foreach (var item in FireBaseService.data)
                    {
                        int salesAmount = 0;

                        // Ürünün satış miktarını string olarak alır
                        string salesString = item.Value["SalesAmount"].ToString() ?? "";

                        // Satış miktarını güvenli bir şekilde int'e dönüştürür
                        int.TryParse(salesString, out salesAmount);

                        // Eğer bu ürünün satış miktarı en yüksekse veya eşitse güncel en iyi ürünü atar
                        if (salesAmount >= topProductSales)
                        {
                            topProductSales = salesAmount;
                            topProductName = item.Value.Name;
                        }
                    }

                    // Eğer en çok satan ürünün satış miktarı 0'dan büyükse, label’a ürün adını yazar
                    // Aksi durumda "-" olarak bırakır
                    if (topProductSales > 0)
                        bestSellingLabel.Text = topProductName;
                    else
                        bestSellingLabel.Text = "-";
                }
            }
            catch
            {
                // Herhangi bir hata oluşursa kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }

        public async Task LoadYearlySalesChart()
        {
            try
            {
                // İnternet bağlantısının olup olmadığını kontrol eder
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Güncel yılı alır
                    int newDate = int.Parse(DateTime.Now.Year.ToString());

                    // 5 yıl öncesinden başlayarak geçmiş yılları kapsar
                    int oldDate = newDate - 5;

                    // Her yılın toplam satış değerini tutacak sözlük (dictionary)
                    Dictionary<int, double> yearlyValues = new Dictionary<int, double>();

                    // Belirlenen yıllar aralığında her yıl için başlangıç değeri 0 atanır
                    for (int y = oldDate; y <= int.Parse(DateTime.Now.Year.ToString()); y++)
                    {
                        yearlyValues[y] = 0;
                    }

                    // Firebase'den kullanıcının kasa (safeTransaction) verilerini çeker
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safeTransaction");

                    // Eğer veri varsa, yıllık satış toplamlarını hesaplar
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            // Kasa açıklaması (örnek: Ürün Satışı - Fatura No:123)
                            string description = item.Value.BalanceDescription;

                            // İşlem tarihi (örnek: 12.03.2024)
                            string date = item.Value.Time;

                            // Eğer açıklama boş değilse ve satış işlemi değilse, atla
                            if (description != null)
                            {
                                if (!description.Contains("Ürün Satışı - Fatura No:"))
                                    continue;
                            }

                            // Tarih formatı geçerliyse DateTime’a dönüştürür
                            if (DateTime.TryParse(date, out DateTime parsedDate))
                            {
                                int year = parsedDate.Year; // İşlemin yapıldığı yılı alır

                                // Sözlükte bu yıl yoksa ekler
                                if (!yearlyValues.ContainsKey(year))
                                    yearlyValues[year] = 0;

                                // Bu yılın toplam satışına işlem tutarını ekler
                                yearlyValues[year] += double.Parse(item.Value.Balance.ToString());
                            }
                        }
                    }

                    // Grafik verilerini temizler ve yeniden başlatır
                    yearlySalesChart.Datasets.Clear();

                    // Grafik stilini uygular (örnek: renk, çizgi kalınlığı vb.)
                    StyleChart(yearlySalesChart);

                    // Yıllık satışları gösterecek yeni veri seti oluşturur
                    var yearlySales = new GunaLineDataset
                    {
                        Label = "Yıllık Satışlar",                 // Grafiğin başlığı
                        PointStyle = PointStyle.Circle,           // Nokta stili
                        BorderWidth = 1,                          // Çizgi kalınlığı
                        FillColor = Color.FromArgb(50, 231, 76, 60),  // Alt dolgu rengi (şeffaf kırmızı ton)
                        BorderColor = Color.FromArgb(231, 76, 60),    // Çizgi rengi (kırmızı)
                        PointRadius = 2                           // Nokta boyutu
                    };

                    // Hesaplanan yıllık satış verilerini grafiğe ekler (yıl -> satış değeri)
                    foreach (var year in yearlyValues.OrderBy(y => y.Key))
                        yearlySales.DataPoints.Add(year.Key.ToString(), year.Value);

                    // Veri setini grafiğe ekler
                    yearlySalesChart.Datasets.Add(yearlySales);

                    // Grafiği günceller, böylece yeni veriler ekranda görünür
                    yearlySalesChart.Update();
                }
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }

        public async Task LoadMonthlySalesChart()
        {
            try
            {
                // İnternet bağlantısının olup olmadığını kontrol eder
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // 12 ay için satış değerlerini tutacak dizi (0'dan başlar)
                    double[] monthlyValues = new double[12];

                    // Grafik için ay isimlerini tutar (kısaltmalar)
                    string[] monthNames = { "Oca", "Şub", "Mar", "Nis", "May", "Haz", "Tem", "Ağu", "Eyl", "Eki", "Kas", "Ara" };

                    // Firebase'den kullanıcıya ait kasa işlemlerini (safeTransaction) yükler
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safeTransaction");

                    // Eğer veri varsa, aylık satış toplamlarını hesaplar
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            // İşlem açıklaması (örnek: Ürün Satışı - Fatura No:123)
                            string description = item.Value.BalanceDescription;

                            // İşlem tarihi
                            string date = item.Value.Time;

                            // Eğer açıklama varsa ve ürün satışı değilse, atla
                            if (description != null)
                            {
                                if (!description.Contains("Ürün Satışı - Fatura No:"))
                                    continue;
                            }

                            // Tarih geçerliyse DateTime’a çevirir
                            if (DateTime.TryParse(date, out DateTime parsedDate))
                                // İlgili ayın değerine satış tutarını ekler (Month 1-12 arası olduğu için -1)
                                monthlyValues[parsedDate.Month - 1] += double.Parse(item.Value.Balance.ToString());
                        }
                    }

                    // Grafik veri setlerini temizler ve grafiği başlatır
                    monthlySalesChart.Datasets.Clear();
                    StyleChart(monthlySalesChart);

                    // Aylık satışları gösterecek yeni veri seti oluşturur
                    var monthlySales = new GunaLineDataset
                    {
                        Label = "Aylık Satışlar",                  // Grafiğin başlığı
                        PointStyle = PointStyle.Circle,           // Nokta stili
                        BorderWidth = 1,                          // Çizgi kalınlığı
                        FillColor = Color.FromArgb(50, 231, 76, 60),  // Alt dolgu rengi
                        BorderColor = Color.FromArgb(231, 76, 60),    // Çizgi rengi
                        PointRadius = 2                           // Nokta boyutu
                    };

                    // Ay isimlerini ve satış değerlerini veri setine ekler
                    for (int i = 0; i < 12; i++)
                        monthlySales.DataPoints.Add(monthNames[i], monthlyValues[i]);

                    // Veri setini grafiğe ekler
                    monthlySalesChart.Datasets.Add(monthlySales);

                    // Grafiği günceller, yeni veriler ekranda görünür
                    monthlySalesChart.Update();
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }

        public async Task LoadWeeklySalesChart()
        {
            try
            {
                // İnternet bağlantısının olup olmadığını kontrol eder
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Haftanın 7 günü için satış değerlerini tutacak dizi (0 = Pazartesi, ..., 6 = Pazar)
                    double[] days = new double[7];

                    // Haftanın günlerinin isimleri kısaltmalarla
                    string[] dayNames = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };

                    // Firebase'den kullanıcıya ait kasa işlemlerini yükler
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safeTransaction");

                    // Veri varsa, haftalık satış toplamlarını hesaplar
                    if (FireBaseService.data != null)
                    {
                        foreach (var item in FireBaseService.data)
                        {
                            if (item.Value == null) continue;

                            // İşlem açıklaması
                            string description = item.Value.BalanceDescription;

                            // İşlem tarihi
                            string dateStr = item.Value.Time;

                            // Eğer açıklama varsa ve ürün satışı değilse, atla
                            if (description != null && !description.Contains("Ürün Satışı - Fatura No:"))
                                continue;

                            double amount = 0;

                            // İşlem tutarını double'a güvenli bir şekilde çevirir
                            if (item.Value.Balance != null && double.TryParse(item.Value.Balance.ToString(), out amount))
                            {
                                // Tarih geçerliyse DateTime’a çevirir
                                if (DateTime.TryParse(dateStr, out DateTime parsedDate))
                                {
                                    // İşlem gününe göre dizideki ilgili indekse satış tutarını ekler
                                    switch (parsedDate.DayOfWeek)
                                    {
                                        case DayOfWeek.Monday: days[0] += amount; break;
                                        case DayOfWeek.Tuesday: days[1] += amount; break;
                                        case DayOfWeek.Wednesday: days[2] += amount; break;
                                        case DayOfWeek.Thursday: days[3] += amount; break;
                                        case DayOfWeek.Friday: days[4] += amount; break;
                                        case DayOfWeek.Saturday: days[5] += amount; break;
                                        case DayOfWeek.Sunday: days[6] += amount; break;
                                    }
                                }
                            }
                        }
                    }

                    // Grafik veri setlerini temizler ve grafiği başlatır
                    weeklySalesChart.Datasets.Clear();
                    StyleChart(weeklySalesChart);

                    // Haftalık satışları gösterecek yeni veri seti oluşturur
                    var weeklySales = new GunaLineDataset
                    {
                        Label = "Haftalık Satışlar",                 // Grafiğin başlığı
                        PointStyle = PointStyle.Circle,            // Nokta stili
                        BorderWidth = 1,                           // Çizgi kalınlığı
                        FillColor = Color.FromArgb(50, 231, 76, 60),  // Alt dolgu rengi
                        BorderColor = Color.FromArgb(231, 76, 60),    // Çizgi rengi
                        PointRadius = 2                            // Nokta boyutu
                    };

                    // Gün isimlerini ve satış değerlerini veri setine ekler
                    for (int i = 0; i < 7; i++)
                        weeklySales.DataPoints.Add(dayNames[i], days[i]);

                    // Veri setini grafiğe ekler
                    weeklySalesChart.Datasets.Add(weeklySales);

                    // Grafiği günceller, yeni veriler ekranda görünür
                    weeklySalesChart.Update();
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya mesaj gösterir
                InfoMessages.Error();
            }
        }
        private void StyleChart(Guna.Charts.WinForms.GunaChart chart)
        {
            // Grafikteki legend (etiket kutusu) görünümünü kapatır
            chart.Legend.Display = false;

            // Y eksenindeki grid çizgilerinin rengini açık gri yapar
            chart.YAxes.GridLines.Color = Color.FromArgb(220, 220, 220);

            // X eksenindeki grid çizgilerini gizler
            chart.XAxes.GridLines.Display = false;

            // Y eksenindeki değerlerin yazı boyutunu ayarlar
            chart.YAxes.Ticks.Font.Size = 10;

            // X eksenindeki değerlerin yazı boyutunu ayarlar
            chart.XAxes.Ticks.Font.Size = 10;
        }
    }
}