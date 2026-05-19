using FireSharp.Response; // Firebase yanıtları için
using Newtonsoft.Json; // JSON parse ve serialize için
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunTakipProgrami.Side_Pages.Stock_Screen
{
    public partial class StockOutput : Form
    {
        public StockOutput()
        {
            InitializeComponent(); // Form bileşenlerini başlat
        }

        // Ana stok ekranına referans
        public StockScreen stockScreenForm { get; set; } = null!;

        // Ürün bilgilerini tutacak değişkenler
        string barcode = null, stockNumber = null, name = null, category = null, purchasePrice = null, brand = null, unit = null, vat = null, stock = null, salesPrice = null, image = null, productId = null;

        /*/ Click Event: Stok çıkışı butonu /*/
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

                    bool productFound = false;

                    if (FireBaseService.data != null)
                    {
                        // Ürünleri tek tek kontrol et
                        foreach (var item in FireBaseService.data)
                        {
                            if (item.Value["StockNumber"].ToString() == stockCodeTextBox.Text)
                            {
                                // Ürün bulundu, bilgileri değişkenlere ata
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
                                break;
                            }
                        }
                    }

                    if (!productFound)
                    {
                        // Ürün bulunamazsa uyarı ver
                        MessageBox.Show("Sistemde girdiğiniz stok numarasına eşleşen herhangi bir ürün kaydı bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Firebase’den ürün detayını al
                    FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}/products/{productId}");
                    dynamic data = JsonConvert.DeserializeObject<dynamic>(response.Body);

                    decimal oldStock = decimal.Parse((string)data.Stock); // Mevcut stok
                    decimal newStock = decimal.Parse(stockAmountNumericUpDown.Value.ToString()); // Çıkartılacak miktar
                    decimal result = 0;

                    // Çıkartılacak stok mevcut stoktan fazla olamaz
                    if (oldStock >= newStock)
                        result = oldStock - newStock;
                    else if (newStock > oldStock)
                    {
                        MessageBox.Show("Girilen yeni stok değeri, mevcut stok miktarından fazla olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Firebase’e güncellenecek ürün bilgisi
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
                        Stock = result.ToString(), // Güncellenmiş stok
                        SalesPrice = salesPrice,
                        Image = image,
                    };

                    // Stok çıkışı transaction kaydı
                    var stockTransactionAdd = new
                    {
                        Name = name,
                        StockNumber = stockNumber,
                        Stock = stockAmountNumericUpDown.Value.ToString(), // Çıkartılan miktar
                        StockDescription = descriptionRichTextBox.Text, // Kullanıcı açıklaması
                        Transaction = "Stok Girişi", // ⚠ Burada yanlışlık var, "Stok Çıkışı" olmalı
                        Time = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss", new System.Globalization.CultureInfo("tr-TR")),
                    };

                    string stockTransactionId = Guid.NewGuid().ToString(); // Benzersiz ID

                    // Firebase’e güncelleme ve transaction kaydı gönder
                    await FireBaseService.client.UpdateAsync($"users/{UserInformation.userId}/products/{productId}", stockUpdate);
                    await FireBaseService.client.SetAsync($"users/{UserInformation.userId}/stockTransaction/{stockTransactionId}", stockTransactionAdd);

                    // Stok ekranını yenile
                    stockScreenForm.LoadListDataGrid(UserInformation.userId, stockScreenForm.productListData);
                    stockScreenForm.LoadListTransactionDataGrid(UserInformation.userId, stockScreenForm.productTransactionsData);
                    stockScreenForm.mainScreenForm.StockAndProductCount();

                    InfoMessages.Information(); // Başarı mesajı göster
                    this.Close(); // Formu kapat
                }
            }
            catch
            {
                InfoMessages.Error(); // Hata durumunda
            }
        }

        /*/ KeyPress Event: Sadece rakam /*/
        private void stockAmountNumericUpDown_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Rakam değilse engelle
            }
        }

        private void stockCodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Rakam değilse engelle
            }
        }
    }
}
