using FireSharp.Response; // Firebase’den yanıt almak için gerekli
using Newtonsoft.Json; // JSON verilerini parse ve serialize etmek için
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // Windows Form için gerekli

namespace UrunTakipProgrami.Side_Pages.Stock_Screen
{
    public partial class StockEdit : Form
    {
        public StockEdit()
        {
            InitializeComponent(); // Formdaki tüm UI bileşenlerini başlatır
        }

        // Ana stok ekranına erişmek için referans
        public StockScreen stockScreenForm { get; set; } = null;

        // Ürün bilgilerini tutacak değişkenler
        string barcode = null, stockNumber = null, name = null, category = null, purchasePrice = null, brand = null, unit = null, vat = null, stock = null, salesPrice = null, image = null, productId = null;

        /*/ Click Event: Stok güncelleme butonu /*/
        private async void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısını kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Firebase’den ürünleri yükle
                    await FireBaseService.LoadDataAsync($"users/{UserInformation.userId}/products");

                    bool productFound = false; // Ürün bulunup bulunmadığını kontrol etmek için

                    if (FireBaseService.data != null)
                    {
                        // FireBase’deki tüm ürünleri tek tek kontrol et
                        foreach (var item in FireBaseService.data)
                        {
                            // Girilen stok numarasıyla eşleşen ürün var mı kontrol et
                            if (item.Value["StockNumber"].ToString() == stockCodeTextBox.Text)
                            {
                                // Ürünün bilgilerini değişkenlere ata
                                productId = item.Key;
                                barcode = item.Value["Barcode"];
                                stockNumber = item.Value["StockNumber"];
                                name = item.Value["Name"];
                                category = item.Value["Category"];
                                purchasePrice = item.Value["PurchasePrice"];
                                brand = item.Value["Brand"];
                                unit = item.Value["Unit"];
                                vat = item.Value["VAT"];
                                stock = item.Value["Stock"];
                                salesPrice = item.Value["SalesPrice"];
                                image = item.Value["Image"];
                                productFound = true;
                                break; // Ürünü bulunca döngüden çık
                            }
                        }
                    }

                    if (!productFound)
                    {
                        // Ürün bulunamazsa kullanıcıya uyarı ver
                        MessageBox.Show("Sistemde girdiğiniz stok numarasına eşleşen herhangi bir ürün kaydı bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Güncellenecek stok verisi
                    var stockUpdate = new
                    {
                        Barcode = barcode,
                        StockNumber = stockNumber,
                        Name = name,
                        Category = category,
                        PurchasePrice = purchasePrice,
                        Brand = brand,
                        Unit = unit,
                        VAT = vat,
                        Stock = stockAmountTextBox.Text, // Kullanıcının girdiği yeni stok miktarı
                        SalesPrice = salesPrice,
                        Image = image,
                    };

                    // Stok işlemi (transaction) kaydı oluşturma
                    var stockTransactionAdd = new
                    {
                        Name = name,
                        StockNumber = stockNumber,
                        Stock = stockAmountTextBox.Text, // Yeni stok miktarı
                        StockDescription = descriptionRichTextBox.Text, // Kullanıcının girdiği açıklama
                        Transaction = "Stok Düzenlemesi", // İşlem tipi
                        Time = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss", new System.Globalization.CultureInfo("tr-TR")), // İşlem zamanı (TR formatında)
                    };

                    string stockTransactionId = Guid.NewGuid().ToString(); // Her transaction için benzersiz ID

                    // Firebase’de ürün bilgisini güncelle
                    await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/products/{productId}", stockUpdate);

                    // Firebase’de transaction kaydı oluştur
                    await FireBaseService.client.SetAsync($"users/{UserInformation.userId}/stockTransaction/{stockTransactionId}", stockTransactionAdd);

                    // Stok ekranındaki datagridleri yenile
                    stockScreenForm.LoadListDataGrid(UserInformation.userId, stockScreenForm.productListData);
                    stockScreenForm.LoadListTransactionDataGrid(UserInformation.userId, stockScreenForm.productTransactionsData);

                    // Ana ekranın stok ve ürün sayısını güncelle
                    stockScreenForm.mainScreenForm.StockAndProductCount();

                    InfoMessages.Information(); // Başarı mesajı göster
                    this.Close(); // Formu kapat
                }
            }
            catch
            {
                InfoMessages.Error(); // Herhangi bir hata durumunda hata mesajı
            }
        }

        /*/ KeyPress Event: Yalnızca rakam girişi için /*/
        private void stockAmountTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true; // Rakam değilse giriş engellenir
        }

        private void stockCodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true; // Rakam değilse giriş engellenir
        }
    }
}
