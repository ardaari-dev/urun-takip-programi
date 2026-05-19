using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp;
using FireSharp.Config;
using FireSharp.Response;
using FireSharp.Interfaces;
using Newtonsoft.Json;

namespace UrunTakipProgrami.Side_Pages.Safe_Screen
{
    public partial class SafeAdd : Form
    {
        public SafeAdd()
        {
            InitializeComponent();
        }

        public SafeScreen safeScreenForm { get; set; } = null!;

        /*/ Click Event /*/
        private async void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı var mı kontrol et
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcı kasa adını girmiş mi kontrol et
                    if (!string.IsNullOrEmpty(safeNameTextBox.Text))
                    {
                        try
                        {
                            // Yeni bir benzersiz ID oluştur
                            string safeId = Guid.NewGuid().ToString();

                            // Kaydedilecek veriyi oluştur
                            var safeData = new
                            {
                                Name = safeNameTextBox.Text,                // Kasa adı
                                Description = descriptionRichTextBox.Text,  // Açıklama
                                Balance = 0,                                 // Başlangıç bakiyesi
                            };

                            // Firebase'de yeni kasayı kaydet
                            await FireBaseService.client.SetAsync(
                                $"users/{UserInformation.userId}/safes/{safeId}",
                                safeData
                            );

                            // Safe ekranındaki listeyi yenile
                            await safeScreenForm.LoadSafeAsync(UserInformation.userId, safeScreenForm.safeListData);

                            // İşlem başarılı mesajı göster
                            InfoMessages.Information();

                            // Bu formu kapat
                            this.Close();
                        }
                        catch
                        {
                            // Kaydetme sırasında hata oluşursa göster
                            InfoMessages.Error();
                        }
                    }
                    else
                    {
                        // Kasa adı boşsa uyarı ver
                        MessageBox.Show(
                            "Devam edebilmek için lütfen kasa adını eksiksiz giriniz.",
                            "Uyarı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                }
            }
            catch
            {
                // İnternet bağlantısı veya genel hata durumunda
                InfoMessages.Error();
            }
        }

    }
}
