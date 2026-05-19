using FireSharp.Response;
using Newtonsoft.Json;
using System;
using System.Windows.Forms;
using UrunTakipProgrami.Side_Pages.Safe_Screen;

namespace UrunTakipProgrami
{
    public partial class LicenseActivateForm : Form
    {
        public LicenseActivateForm()
        {
            InitializeComponent();
        }

        /*
         * Kullanıcı lisans anahtarını yazarken
         * otomatik olarak XXXX-XXXX-XXXX formatını oluşturur.
         * Kullanıcıdan format ezberi beklememek için UX iyileştirmesi.
         */
        private void licenseKeyTextBox_TextChanged(object sender, EventArgs e)
        {
            if (licenseKeyTextBox.TextLength == 4)
            {
                licenseKeyTextBox.Text += "-";
                licenseKeyTextBox.SelectionStart = licenseKeyTextBox.Text.Length;
            }

            if (licenseKeyTextBox.TextLength == 9)
            {
                licenseKeyTextBox.Text += "-";
                licenseKeyTextBox.SelectionStart = licenseKeyTextBox.Text.Length;
            }
        }

        /*
         * Form açıldığında internet bağlantısı kontrol edilir.
         * Lisans aktivasyonu online yapılmak zorunda olduğu için
         * kullanıcı en baştan bilgilendirilir.
         */
        private async void LicenseActivateForm_Load(object sender, EventArgs e)
        {
            NetworkConnectionLicense.pictureBox = networkInfoPictureBox;
            NetworkConnectionLicense.label = networkInfoLabel;

            await NetworkConnectionLicense.checkControl();
        }

        /*
         * Lisans aktivasyon sürecinin tamamı burada yönetilir.
         * Bu buton basıldığında lisans gerçekten bu cihaza bağlanır.
         */
        private async void licenseActiveButton_Click(object sender, EventArgs e)
        {
            string licenseKey =
                licenseKeyTextBox.Text.Trim().ToUpper();

            // Boş veya eksik lisans anahtarı kontrolü
            if (string.IsNullOrWhiteSpace(licenseKey) ||
                licenseKey.Length < 14)
            {
                MessageBox.Show("Lütfen geçerli bir lisans anahtarı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                /*
                 * Firebase'den lisans kaydı çekilir.
                 * Eğer yoksa kullanıcıya net mesaj verilir.
                 */
                var response =
                    await FireBaseService.client.GetAsync($"licenses/key/{licenseKey}");

                if (response.Body == "null")
                {
                    MessageBox.Show("Lisans bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dynamic data =
                    JsonConvert.DeserializeObject<dynamic>(response.Body);

                /*
                 * Süresi dolmuş lisanslar aktivasyona kesinlikle izin vermez.
                 * Panel tarafındaki kontrol client tarafında da garanti altına alınır.
                 */
                if (data.isExpired == true)
                {
                    MessageBox.Show("Lisansın süresi dolmuş.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                /*
                 * Panelden pasif yapılmış lisanslar da aktive edilemez.
                 * Bu kontrol crack girişimlerine karşı kritik.
                 */
                if (data.isActive == false)
                {
                    MessageBox.Show("Lisans aktif değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                /*
                 * HWID eşleştirme mantığı:
                 * - Eğer Firebase'de HWID yoksa: bu cihaz lisansı sahiplenir
                 * - Varsa ve farklıysa: lisans başka bilgisayarda kullanılıyor
                 */
                string currentHwid = LicenseManager.GetHWID();

                if (data.hwid == null)
                {
                    /*
                     * Lisans ilk kez aktive ediliyor.
                     * Bu noktada HWID Firebase'e yazılır.
                     * Kullanıcıdan tekrar aktivasyon istenir
                     * (bilinçli olarak iki adımlı yapılmıştır).
                     */
                    await FireBaseService.client.UpdateAsync(
                        $"licenses/key/{licenseKey}",
                        new
                        {
                            hwid = currentHwid
                        });

                    MessageBox.Show(
                        "Lisans cihazınıza tanımlandı. Lütfen devam etmek için lisansı tekrar aktifleştirin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                /*
                 * Eğer bu cihaz daha önce lisanslanmışsa
                 * local lisans dosyası oluşturulur ve program açılır.
                 */
                if (currentHwid == data.hwid?.ToString())
                {
                    // Lokal license.json oluşturulur
                    LicenseManager.SaveLocal(licenseKey);

                    MessageBox.Show(
                        "Lisans başarıyla aktifleştirildi.",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    /*
                     * Restart yapılmasının sebebi:
                     * Uygulama açılışında lisans kontrol akışına
                     * temiz şekilde düşmek.
                     */
                    Application.Restart();
                    Environment.Exit(0);
                }
                else
                {
                    /*
                     * HWID uyuşmuyorsa bu lisans başka bir bilgisayarda kullanılıyor demektir.
                     */
                    MessageBox.Show("Lisans başka bir bilgisayara ait.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için genel yakalama
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void workspaceLoginLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            WorkspaceLoginScreen workspaceLoginScreen = new WorkspaceLoginScreen();
            this.Hide();
            workspaceLoginScreen.ShowDialog();
        }
    }
}