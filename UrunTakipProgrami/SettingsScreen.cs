using FireSharp.Response;
using Newtonsoft.Json;

namespace UrunTakipProgrami
{
    public partial class SettingsScreen : Form
    {
        public SettingsScreen()
        {
            InitializeComponent();
        }

        /*/ Load Event /*/
        private async void SettingsScreen_Load(object sender, EventArgs e)
        {
            try
            {
                // Öncelikle internet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Kullanıcı verileri Firebase'den asenkron olarak çekiliyor
                    var userData = await GetUserDataAsync();

                    if (userData != null)
                    {
                        // Eğer veri geldiyse, ilgili TextBox'lar kullanıcı bilgileriyle dolduruluyor
                        nameTextBox.Text = userData.Name;
                        surnameTextBox.Text = userData.Surname;
                        emailTextBox.Text = userData.Email;
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata oluşursa kullanıcıya bilgi mesajı gösteriliyor
                InfoMessages.Error(ex.Message);
            }
        }


        /*/ Click Event /*/
        private void accountDeleteButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bu özellik şu anda teknik bir çalışma nedeniyle kullanılamamaktadır. Anlayışınız için teşekkür ederiz.", "İşlem Başarısız", MessageBoxButtons.OK,MessageBoxIcon.Hand);
        }
        private async void changePasswordButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Kullanıcıya şifre sıfırlama işlemi için onay soruluyor
                    DialogResult result = MessageBox.Show(
                        "Şifrenizi sıfırlamak için gerekli bağlantı, kayıtlı e-posta adresinize gönderilecektir. Onaylıyor musunuz?",
                        "İşlem Bekleniyor",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Asterisk
                    );

                    if (result == DialogResult.Yes)
                    {
                        // E-posta adresi boşsa uyarı veriliyor
                        if (string.IsNullOrEmpty(emailTextBox.Text))
                        {
                            MessageBox.Show(
                                "E-Posta adresi bilgisi alınamadı. Lütfen oturumu kapatıp tekrar giriş yapmayı deneyin.",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                        else
                        {
                            // E-posta adresi varsa şifre sıfırlama maili gönderiliyor
                            await FireBaseService.SendPasswordResetEmail(emailTextBox.Text);
                        }
                    }
                    else
                    {
                        // Kullanıcı hayır dediğinde işlem iptal ediliyor
                        return;
                    }
                }
            }
            catch
            {
                // Herhangi bir hata oluşursa kullanıcıya genel hata mesajı gösteriliyor
                InfoMessages.Error();
            }
        }

        private void accountInformationEditButton_Click(object sender, EventArgs e)
        {
            nameTextBox.Enabled = true;
            surnameTextBox.Enabled = true;
        }
        private async void accountInformationCancelButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    nameTextBox.Enabled = false;
                    surnameTextBox.Enabled = false;
                    // Kullanıcı verileri Firebase'den çekiliyor
                    var userData = await GetUserDataAsync();

                    if (userData != null)
                    {
                        // TextBox'lara kullanıcı bilgileri geri yükleniyor
                        nameTextBox.Text = userData.Name;
                        surnameTextBox.Text = userData.Surname;
                        emailTextBox.Text = userData.Email;
                    }
                }
            }
            catch (Exception ex)
            {
                // Herhangi bir hata oluşursa kullanıcıya mesaj gösteriliyor
                InfoMessages.Error(ex.Message);
            }
        }

        private async void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // TextBox'lar düzenleme modunda mı kontrol ediliyor
                    if (nameTextBox.Enabled == true && surnameTextBox.Enabled == true)
                    {
                        // Gerekli alanların boş olup olmadığı kontrol ediliyor
                        if (string.IsNullOrEmpty(nameTextBox.Text) || string.IsNullOrEmpty(surnameTextBox.Text) || string.IsNullOrEmpty(emailTextBox.Text))
                        {
                            MessageBox.Show("İşleme devam etmek için gerekli tüm alanları eksiksiz doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            // Kullanıcı verilerini güncellemek için nesne hazırlanıyor
                            var userUpdate = new
                            {
                                Name = nameTextBox.Text,
                                Surname = surnameTextBox.Text,
                                Email = emailTextBox.Text,
                            };

                            try
                            {
                                // Firebase üzerinden kullanıcı verileri güncelleniyor
                                FirebaseResponse response = await FireBaseService.client.SetAsync($"users/{UserInformation.userId}", userUpdate);
                                InfoMessages.Information(); // İşlem başarılı mesajı

                                // Güncellenmiş kullanıcı verileri tekrar çekiliyor ve TextBox'lara yükleniyor
                                var userData = await GetUserDataAsync();
                                if (userData != null)
                                {
                                    nameTextBox.Text = userData.Name;
                                    surnameTextBox.Text = userData.Surname;
                                    emailTextBox.Text = userData.Email;
                                }
                                nameTextBox.Enabled = false;
                                surnameTextBox.Enabled = false;
                            }
                            catch
                            {
                                // Firebase güncelleme sırasında hata olursa mesaj gösteriliyor
                                InfoMessages.Error();
                                return;
                            }
                        }
                    }
                    else
                    {
                        // Düzenleme modu aktif değilse kullanıcı uyarılıyor
                        MessageBox.Show("Bu işlem için düzenleme modu gereklidir. Lütfen düzenleme modunu aktif edip tekrar deneyiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            catch
            {
                // Herhangi bir beklenmedik hata durumunda kullanıcı bilgilendiriliyor
                InfoMessages.Error();
            }
        }


        /*/ Methods /*/
        /// Firebase üzerinden mevcut kullanıcının verilerini çeker.
        /// Kullanıcı verilerini dinamik bir nesne olarak döner. Eğer veri alınamazsa null döner.
        private async Task<dynamic> GetUserDataAsync()
        {
            try
            {
                // İnternet bağlantısı kontrol ediliyor
                bool isConnected = await NetworkConnection.IsConnectedAsync();

                if (isConnected)
                {
                    // Firebase'den kullanıcı verileri çekiliyor
                    FirebaseResponse response = await FireBaseService.client.GetAsync($"users/{UserInformation.userId}");

                    // Eğer veri null değilse JSON parse edilerek dinamik nesne olarak döndürülüyor
                    if (response.Body != "null")
                        return JsonConvert.DeserializeObject<dynamic>(response.Body);
                }
            }
            catch
            {
                // Hata durumunda kullanıcı bilgilendiriliyor
                InfoMessages.Error("Kullanıcı verileri alınamadı.");
            }

            // Eğer veri alınamazsa null döndürülüyor
            return null;
        }

    }
}
