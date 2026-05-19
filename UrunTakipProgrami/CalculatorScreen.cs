using System;

// Uygulamanın genel isim alanı (namespace)
namespace UrunTakipProgrami
{
    // Hesap makinesi ekranını (Form) temsil eden sınıf
    public partial class CalculatorScreen : Form
    {
        // Formun yapıcı metodu (constructor). Form oluşturulduğunda ilk çalışır.
        public CalculatorScreen()
        {
            // Form üzerindeki bileşenleri (butonlar, metin kutusu vb.) başlatır.
            InitializeComponent();
        }

        // Genel Değişken Tanımlamaları

        // Yapılacak matematiksel işlemi (+, -, *, / vb.) tutar.
        char process;
        // Yeni bir sayı girileceği zaman TextBox'ın temizlenip temizlenmeyeceğini belirler.
        bool numberClear;
        // Hesaplamada kullanılacak ilk sayıyı tutar.
        double numberFirst;
        // Hesaplamada kullanılacak ikinci sayıyı tutar.
        double numberSecond;
        // Hesaplama sonucunu tutar.
        double result;

        // Rakam Tuşları için Olay İşleyicileri (1'den 0'a kadar)

        // "1" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_One_Button_Click(object sender, EventArgs e)
        {
            // Eğer bir işlemden sonra yeni bir sayı giriliyorsa ekranı temizle.
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false; // Temizleme yapıldığı için bayrağı sıfırla.
            }
            // Eğer ekranda sadece "0" varsa, "1" yazılmadan önce "0"ı sil.
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            // Ekrana "1" rakamını ekle.
            resultTextBox.Text += "1";
        }

        // "2" butonuna tıklandığında çalışır. (Yukarıdaki 1 ile aynı mantık)
        private void calculatorEntryKeyboard_Two_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "2"; // Ekrana "2" rakamını ekle.
        }

        // "3" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_Three_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "3"; // Ekrana "3" rakamını ekle.
        }

        // "4" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_Four_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "4"; // Ekrana "4" rakamını ekle.
        }

        // "5" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_Five_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "5"; // Ekrana "5" rakamını ekle.
        }

        // "6" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_Six_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "6"; // Ekrana "6" rakamını ekle.
        }

        // "7" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_Seven_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "7"; // Ekrana "7" rakamını ekle.
        }

        // "8" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_Eight_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "8"; // Ekrana "8" rakamını ekle.
        }

        // "9" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_Nine_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "9"; // Ekrana "9" rakamını ekle.
        }

        // "0" butonuna tıklandığında çalışır.
        private void calculatorEntryKeyboard_Zero_Button_Click(object sender, EventArgs e)
        {
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            // Not: Tekrarlanan "0" girişini (000 gibi) engellemek için ek kontrol gerekebilir, ancak mevcut mantık sıfırı temizleyerek çalışır.
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();
            resultTextBox.Text += "0"; // Ekrana "0" rakamını ekle.
        }

        // Ondalık Ayırıcı (Virgül) Tuşu
        private void calculatorEntryKeyboard_Comma_Button_Click(object sender, EventArgs e)
        {
            // Eğer yeni bir sayı girme modundaysa ekranı temizle.
            if (numberClear == true)
            {
                resultTextBox.Clear();
                numberClear = false;
            }
            // Eğer ekranda sadece "0" varsa, virgül eklenmeden önce "0"ı sil.
            if (resultTextBox.Text == "0")
                resultTextBox.Clear();

            // Not: Virgülün sadece bir kez eklendiğinden emin olmak için bir kontrol eklemek iyi olabilir.
            // Örneğin: if (!resultTextBox.Text.Contains(","))
            resultTextBox.Text += ","; // Ekrana ondalık ayırıcıyı (virgül) ekle.
        }

        // Geri Silme (BackSpace) Tuşu
        private void calculatorEntryKeyboard_Delete_Button_Click(object sender, EventArgs e)
        {
            // Metin kutusunda karakter varsa
            if (resultTextBox.TextLength > 0)
            {
                // Son karakteri silerek metni günceller.
                resultTextBox.Text = resultTextBox.Text.Substring(0, resultTextBox.Text.Length - 1);
                // İmleci metnin sonuna taşır.
                resultTextBox.SelectionStart = resultTextBox.Text.Length;
            }
        }

        // Tamamen Temizleme (Clear) Tuşu - C
        private void calculator_C_Button_Click(object sender, EventArgs e)
        {
            // Hesaplama için tutulan tüm değerleri sıfırlar.
            numberFirst = 0;
            numberSecond = 0;
            result = 0;
            // Ekranı "0" olarak ayarlar.
            resultTextBox.Text = "0";
        }

        // Toplama (+) Tuşu
        private void calculator_Plus_Button_Click(object sender, EventArgs e)
        {
            // İşlem türünü '+' olarak ayarlar.
            process = '+';
            // Bir sonraki tuşlama için ekranın temizleneceğini belirtir.
            numberClear = true;
            // Ekranda girili olan değeri ilk sayı olarak kaydeder.
            numberFirst = Convert.ToDouble(resultTextBox.Text);
        }

        // Eşittir (=) Tuşu - Hesaplamayı Gerçekleştirir
        private void calculator_Equals_Button_Click(object sender, EventArgs e)
        {
            // Hata yakalama bloğu (örneğin, geçersiz bir işlem veya bölme hatası durumunda).
            try
            {
                // Ekranda girili olan değeri ikinci sayı olarak kaydeder.
                numberSecond = Convert.ToDouble(resultTextBox.Text);
                result = 0; // Sonucu sıfırla (her ihtimale karşı).

                // Seçilen işleme göre hesaplama yapar.
                switch (process)
                {
                    case '+':
                        result = numberFirst + numberSecond; // Toplama
                        break;
                    case '-':
                        result = numberFirst - numberSecond; // Çıkarma
                        break;
                    case '*':
                        result = numberFirst * numberSecond; // Çarpma
                        break;
                    case '/':
                        result = numberFirst / numberSecond; // Bölme
                        break;
                    case '%':
                        result = (numberFirst * numberSecond) / 100; // Yüzde hesaplama (İlk sayının, İkinci sayı kadar yüzdesi)
                        break;
                }

                // Hesaplama sonucunu ekranda gösterir.
                resultTextBox.Text = result.ToString();
            }
            catch
            {
                // Hesaplama sırasında bir hata oluşursa (örneğin, sayı formatı hatası), hata mesajını gösterir.
                InfoMessages.Error();
            }
        }

        // Yüzde (%) Tuşu
        private void calculator_Percent_Button_Click(object sender, EventArgs e)
        {
            // İşlem türünü '%' olarak ayarlar.
            process = '%';
            // Bir sonraki tuşlama için ekranın temizleneceğini belirtir.
            numberClear = true;
            // Ekranda girili olan değeri ilk sayı olarak kaydeder.
            numberFirst = Convert.ToDouble(resultTextBox.Text);
        }

        // Bölme (/) Tuşu
        private void calculator_Division_Button_Click(object sender, EventArgs e)
        {
            // İşlem türünü '/' olarak ayarlar.
            process = '/';
            // Bir sonraki tuşlama için ekranın temizleneceğini belirtir.
            numberClear = true;
            // Ekranda girili olan değeri ilk sayı olarak kaydeder.
            numberFirst = Convert.ToDouble(resultTextBox.Text);
        }

        // Çarpma (*) Tuşu
        private void calculator_Times_Button_Click(object sender, EventArgs e)
        {
            // İşlem türünü '*' olarak ayarlar.
            process = '*';
            // Bir sonraki tuşlama için ekranın temizleneceğini belirtir.
            numberClear = true;
            // Ekranda girili olan değeri ilk sayı olarak kaydeder.
            numberFirst = Convert.ToDouble(resultTextBox.Text);
        }

        // Çıkarma (-) Tuşu
        private void calculator_Minus_Button_Click(object sender, EventArgs e)
        {
            // İşlem türünü '-' olarak ayarlar.
            process = '-';
            // Bir sonraki tuşlama için ekranın temizleneceğini belirtir.
            numberClear = true;
            // Ekranda girili olan değeri ilk sayı olarak kaydeder.
            numberFirst = Convert.ToDouble(resultTextBox.Text);
        }

        // Metin Kutusuna Klavye Girişi Kontrolü
        // Kullanıcının metin kutusuna klavyeden giriş yaptığında çalışır.
        private void resultTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Girilen karakterin kontrol karakteri (BackSpace, Enter vb.) OLMADIĞINI VE
            // rakam OLMADIĞINI VE
            // virgül (ondalık ayırıcı) OLMADIĞINI kontrol eder.
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                // Eğer yukarıdaki koşul sağlanıyorsa (yani izin verilmeyen bir karakter girilmişse)
                // e.Handled = true yaparak karakterin metin kutusuna yazılmasını engeller.
                e.Handled = true;
            }
        }
    }
}