using System.Collections;
using UrunTakipProgrami.Side_Pages.Safe_Screen;

namespace UrunTakipProgrami
{
    public partial class SafeScreen : Form
    {
        public SafeScreen()
        {
            InitializeComponent();
        }

        // MainScreen formunun bir referansını tutar. 
        // Bu sayede başka formlardan MainScreen'e erişim sağlanabilir.
        public MainScreen mainScreenForm { get; set; } = null!;

        // Kullanıcı kasa işlemleri (safeTransaction) için geçici olarak işlem ID'sini tutar
        string safeTransactionId = null;

        // Kullanıcı kasasının ID'sini geçici olarak tutar
        string safeId = null;


        /*/ Load Event /*/
        private async void SafeScreen_Load(object sender, EventArgs e)
        {
            try
            {
                // Kullanıcının kasalarını Firebase'den yükler ve safeListData kontrolüne ekler
                await LoadSafeAsync(UserInformation.userId, safeListData);

                // Kullanıcının kasa işlemlerini (safeTransaction) Firebase'den yükler ve safeTransactionsData kontrolüne ekler
                LoadSafeTransactionsAsync(UserInformation.userId, safeTransactionsData);

                // Kasa ile ilgili ek verileri yükler (örneğin toplam bakiye veya diğer bilgiler)
                LoadSafeDataAsync();
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı gösterir
                InfoMessages.Error();
            }
        }

        /*/ Click Event /*/
        private void safeAddButton_Click(object sender, EventArgs e)
        {
            SafeAdd safeAdd = new SafeAdd();
            safeAdd.safeScreenForm = this;
            safeAdd.Show();
        }
        private void safeInputButton_Click(object sender, EventArgs e)
        {
            SafeInput safeInput = new SafeInput();
            safeInput.safeScreenForm = this;
            safeInput.Show();
        }
        private void safeOutputButton_Click(object sender, EventArgs e)
        {
            SafeOutput safeOutput = new SafeOutput();
            safeOutput.safeScreenForm = this;
            safeOutput.Show();
        }
        private void safeTransferButton_Click(object sender, EventArgs e)
        {
            SafeTransfer safeTransfer = new SafeTransfer();
            safeTransfer.safeScreenForm = this;
            safeTransfer.Show();
        }
        private async void safeDeleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Eğer listede seçili bir satır yoksa veya safeId boşsa uyarı göster ve işlemi durdur
                if (safeListData.SelectedRows.Count == 0 || string.IsNullOrEmpty(safeId))
                {
                    MessageBox.Show("Lütfen önce listeden silmek istediğiniz satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kullanıcıdan silme işlemi için onay al
                DialogResult result = MessageBox.Show("Seçili kaydı kalıcı olarak silmek istediğinizden emin misiniz?", "İşlem Bekleniyor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Firebase'den seçili kasayı sil
                    await FireBaseService.client.DeleteAsync($"users/{UserInformation.userId}/safes/{safeId}");

                    // Silme işleminden sonra kasaları yeniden yükle ve listeyi güncelle
                    await LoadSafeAsync(UserInformation.userId, safeListData);

                    // Seçili kasa bakiyesini sıfırla
                    safeSelectedBalanceLabel.Text = "₺0,00";

                    // Toplam bakiyeyi güncelle
                    await TotalBalanceUpdate();
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }

        private void safeEditButton_Click(object sender, EventArgs e)
        {
            SafeEdit safeEdit = new SafeEdit();
            safeEdit.safeScreenForm = this;
            safeEdit.Show();
        }
        private async void safeTransactionsDeleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Eğer listede seçili bir satır yoksa veya safeTransactionId boşsa uyarı göster ve işlemi durdur
                if (safeTransactionsData.SelectedRows.Count == 0 || string.IsNullOrEmpty(safeTransactionId))
                {
                    MessageBox.Show("Lütfen önce listeden silmek istediğiniz satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    // Eğer seçili transaction ID'si null değilse silme işlemini başlat
                    if (safeTransactionId != null)
                    {
                        DialogResult result = new DialogResult();
                        // Kullanıcıdan silme işlemi için onay al
                        result = MessageBox.Show("Seçili kaydı kalıcı olarak silmek istediğinizden emin misiniz?", "İşlem Bekleniyor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            // Firebase'den seçili kasa işlemini sil
                            await FireBaseService.client.DeleteAsync($"users/{UserInformation.userId}/safeTransaction/{safeTransactionId}");

                            // Silme işleminden sonra işlemleri yeniden yükle ve listeyi güncelle
                            LoadSafeTransactionsAsync(UserInformation.userId, safeTransactionsData);

                            // Kasa ile ilgili ek verileri yeniden yükle
                            LoadSafeDataAsync();

                            // MainScreen üzerindeki bugünkü satış bilgisini güncelle
                            mainScreenForm.TodaySalesUpdate();

                            // Kullanıcıya işlem başarılı mesajı göster
                            InfoMessages.Information();

                            // Transaction ID'yi sıfırla
                            safeTransactionId = null;
                        }
                        else
                            return; // Kullanıcı silmeyi iptal ettiyse işlemi durdur
                    }
                    else
                    {
                        // Transaction ID null ise hata mesajı göster
                        InfoMessages.Error();
                        return;
                    }
                }
            }
            catch
            {
                // Hata durumunda kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }


        /*/ TextChanged Event /*/
        private void safeSearchTextBox_TextChanged(object sender, EventArgs e)
        {
            safeDataTimer.Start();
        }
        private void safeTransactionsTextBox_TextChanged(object sender, EventArgs e)
        {
            safeTransactionDataTimer.Start();
        }

        /*/ Tick Event /*/
        private async void safeDataTimer_Tick(object sender, EventArgs e)
        {
            // Timer'ı durdur, böylece fonksiyon tekrar tekrar tetiklenmez
            safeDataTimer.Stop();

            // Arama kutusundaki metni al ve küçük harfe çevir
            string searchText = safeSearchTextBox.Text.Trim().ToLower();

            // Mevcut listeyi temizle
            safeListData.Rows.Clear();

            try
            {
                // İnternet bağlantısı varsa Firebase'den verileri çek
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcının kasalarını Firebase'den yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                    // Veri yoksa işlemi sonlandır
                    if (FireBaseService.data == null)
                        return;

                    // Her bir kasayı kontrol et
                    foreach (var item in FireBaseService.data)
                    {
                        string itemName = item.Value["Name"].ToString().ToLower();

                        // Arama kutusundaki metinle başlayan kasaları listeye ekle
                        if (itemName.StartsWith(searchText))
                        {
                            safeListData.Rows.Add(
                                item.Key,                  // Firebase ID
                                item.Value["Name"],         // Kasa Adı
                                item.Value["Description"],  // Kasa Açıklaması
                                item.Value["Balance"]       // Kasa Bakiyesi
                            );

                            // ID sütununu gizle, kullanıcıya gösterme
                            safeListData.Columns[0].Visible = false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Hata durumunda kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }

        private async void safeTransactionDataTimer_Tick(object sender, EventArgs e)
        {
            // Timer'ı durdur, böylece fonksiyon tekrar tekrar tetiklenmez
            safeTransactionDataTimer.Stop();

            // Arama kutusundaki metni al ve küçük harfe çevir
            string searchText = safeTransactionsTextBox.Text.Trim().ToLower();

            // Mevcut listeyi temizle
            safeTransactionsData.Rows.Clear();

            try
            {
                // İnternet bağlantısı varsa Firebase'den verileri çek
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcının kasa işlemlerini Firebase'den yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safeTransaction");

                    // Veri yoksa işlemi sonlandır
                    if (FireBaseService.data == null)
                        return;

                    // Her bir işlem kaydını kontrol et
                    foreach (var item in FireBaseService.data)
                    {
                        string itemName = item.Value["Name"].ToString().ToLower();

                        // Arama kutusundaki metinle başlayan işlemleri listeye ekle
                        if (itemName.StartsWith(searchText))
                        {
                            safeTransactionsData.Rows.Add(
                                item.Key,                    // Firebase ID
                                item.Value["Name"],           // İşlem yapan kişi/başlık
                                item.Value["Transaction"],    // İşlem türü
                                item.Value["BalanceDescription"], // İşlem açıklaması
                                item.Value["Balance"],        // İşlem tutarı
                                item.Value["Time"]            // İşlem zamanı
                            );

                            // ID sütununu gizle, kullanıcıya gösterme
                            safeTransactionsData.Columns[0].Visible = false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Hata durumunda kullanıcıya hata mesajı göster
                InfoMessages.Error();
            }
        }


        /*/ CellClick Event /*/
        private void safeTransactionsData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Eğer bir satır seçilmişse
            if (safeTransactionsData.SelectedRows.Count > 0)
                // Seçili satırdaki "safeTransactionId" hücresindeki değeri al ve safeTransactionId değişkenine ata
                safeTransactionId = safeTransactionsData.CurrentRow.Cells["safeTransactionId"].Value.ToString() ?? "";
        }

        private void safeListData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Eğer bir satır seçilmişse
            if (safeListData.SelectedRows.Count > 0)
            {
                // Seçili satırdaki "safeId" hücresindeki değeri al ve safeId değişkenine ata
                safeId = safeListData.CurrentRow.Cells["safeId"].Value.ToString() ?? "";

                // Seçili kasanın bakiyesini label'a yazdır (₺ formatında)
                safeSelectedBalanceLabel.Text = "₺" + safeListData.CurrentRow.Cells["balance"].Value.ToString();
            }
        }


        /*/ Methods /*/
        public async void LoadSafeDataAsync()
        {
            // İnternet bağlantısı var mı kontrol ediliyor
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Kullanıcının "safeTransaction" verilerini Firebase üzerinden çekiyoruz
                await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safeTransaction");

                // Gelen işlemleri giriş ve çıkış olarak ayırmak için ArrayList'ler oluşturuluyor
                ArrayList safeInput = new ArrayList();
                ArrayList safeOutput = new ArrayList();

                // Eğer veri null değilse işlemler üzerinde dönülüyor
                if (FireBaseService.data != null)
                {
                    foreach (var item in FireBaseService.data)
                    {
                        var data = item.Value;

                        // Eğer işlem türü "Kasa Girişi" ise safeInput listesine ekleniyor
                        if (data["Transaction"] != null && data["Transaction"].ToString() == "Kasa Girişi")
                            safeInput.Add(data);

                        // Eğer işlem türü "Kasa Çıkışı" ise safeOutput listesine ekleniyor
                        if (data["Transaction"] != null && data["Transaction"].ToString() == "Kasa Çıkışı")
                            safeOutput.Add(data);
                    }
                }

                // Toplam giriş ve çıkış sayıları label'lara yazdırılıyor
                safeListTotalInputLabel.Text = safeInput.Count.ToString();
                safeListTotalOutputLabel.Text = safeOutput.Count.ToString();

                // Kasadaki toplam bakiyeyi güncellemek için metod çağrılıyor
                await TotalBalanceUpdate();
            }
        }

        public async Task LoadSafeAsync(string userId, DataGridView dataGridView)
        {
            // İnternet bağlantısı kontrol ediliyor
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Kullanıcının "safes" verileri Firebase üzerinden çekiliyor
                await FireBaseService.LoadDataAsync($"users/{userId}/safes");

                // DataGridView temizleniyor, önceki veriler ve kolonlar kaldırılıyor
                dataGridView.Rows.Clear();
                dataGridView.Columns.Clear();

                // DataGridView'e kolonlar ekleniyor
                dataGridView.Columns.Add("safeId", "Kasa ID");                 // Kasa ID'si
                dataGridView.Columns.Add("safeName", "Kasa Adı");              // Kasa adı
                dataGridView.Columns.Add("safeDescription", "Kasa Açıklaması");// Kasa açıklaması
                dataGridView.Columns.Add("balance", "Bakiye");                 // Kasa bakiyesi

                // Firebase'den veri geldiyse DataGridView'e ekleniyor
                if (FireBaseService.data != null)
                {
                    foreach (var item in FireBaseService.data)
                    {
                        // Bakiyeyi string olarak alıyoruz
                        string balance = item.Value["Balance"].ToString();

                        // Türk kültürüne göre double'a çeviriyoruz
                        double doubleBalance = double.Parse(balance, new System.Globalization.CultureInfo("tr-TR"));

                        // Double değeri formatlayıp iki ondalık basamakla yazıyoruz
                        string formattedBalance = doubleBalance.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));

                        // DataGridView'e satır olarak ekliyoruz
                        dataGridView.Rows.Add(item.Key, item.Value["Name"], item.Value["Description"], formattedBalance);
                    }
                }

                // Kasa ID kolonu kullanıcıya gösterilmiyor
                dataGridView.Columns[0].Visible = false;
            }
        }

        public async void LoadSafeTransactionsAsync(string userId, DataGridView dataGridView)
        {
            // İnternet bağlantısı kontrol ediliyor
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Kullanıcının "safeTransaction" verileri Firebase üzerinden çekiliyor
                await FireBaseService.LoadDataAsync($"users/{userId}/safeTransaction");

                // DataGridView temizleniyor, önceki veriler ve kolonlar kaldırılıyor
                dataGridView.Rows.Clear();
                dataGridView.Columns.Clear();

                // DataGridView'e kolonlar ekleniyor
                dataGridView.Columns.Add("safeTransactionId", "Kasa İşlem ID"); // İşlem ID'si
                dataGridView.Columns.Add("safeName", "Kasa Adı");               // İşlemin yapıldığı kasa adı
                dataGridView.Columns.Add("safeTransaction", "İşlem");           // İşlem tipi (Giriş/Çıkış vb.)
                dataGridView.Columns.Add("balanceDescription", "İşlem Açıklaması"); // İşlem açıklaması
                dataGridView.Columns.Add("balance", "Bakiye");                  // İşlem tutarı / bakiye
                dataGridView.Columns.Add("time", "İşlem Tarihi");               // İşlem tarihi

                // Firebase'den veri geldiyse DataGridView'e ekleniyor
                if (FireBaseService.data != null)
                {
                    foreach (var item in FireBaseService.data)
                    {
                        // DataGridView'e satır olarak ekliyoruz
                        dataGridView.Rows.Add(
                            item.Key,                        // İşlem ID
                            item.Value["Name"],               // Kasa adı
                            item.Value["Transaction"],        // İşlem tipi
                            item.Value["BalanceDescription"], // İşlem açıklaması
                            item.Value["Balance"],            // İşlem tutarı
                            item.Value["Time"]                // İşlem tarihi
                        );
                    }
                }

                // İşlem ID kolonu kullanıcıya gösterilmiyor
                dataGridView.Columns[0].Visible = false;
            }
        }

        public async Task TotalBalanceUpdate()
        {
            // İnternet bağlantısı kontrol ediliyor
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (isConnected)
            {
                // Kullanıcının "safes" (kasa) verileri Firebase üzerinden çekiliyor
                await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/safes");

                // Toplam bakiye hesaplamak için başlangıç değeri 0
                decimal safeTotalBalance = 0;

                // Firebase'den veri geldiyse her bir kasanın bakiyesi toplam bakiyeye ekleniyor
                if (FireBaseService.data != null)
                {
                    foreach (var item in FireBaseService.data)
                        safeTotalBalance += decimal.Parse(item.Value["Balance"].ToString());
                }

                // Eğer DataGridView boşsa toplam bakiye 0 olarak gösteriliyor
                if (safeListData.Rows.Count == 0)
                    safeTotalBalanceLabel.Text = "₺0,00";
                else
                    // Toplam bakiye formatlı şekilde label üzerinde gösteriliyor
                    safeTotalBalanceLabel.Text = "₺" + safeTotalBalance.ToString("#,##0.00", new System.Globalization.CultureInfo("tr-TR"));
            }
        }

    }
}
