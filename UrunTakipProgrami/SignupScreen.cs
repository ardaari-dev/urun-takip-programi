using FireSharp.Response;
using Newtonsoft.Json;
using System.Text;

namespace UrunTakipProgrami
{
    public partial class SignupScreen : Form
    {
        public SignupScreen()
        {
            InitializeComponent();
        }

        /*/ Load Event /*/
        /// Kayıt ekranı yüklendiğinde çalışır. 
        /// İnternet bağlantısını kontrol eder ve Firebase istemcisini başlatır.
        private async void SignupScreen_Load(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrolü yapılır. Bağlantı yoksa hata fırlatır.
                await NetworkConnection.checkControl();
                await LicenseControl.checkControl();

                // FireBase istemcisi başlatılır
                FireBaseService.client = new FireSharp.FirebaseClient(FireBaseService.config);
            }
            catch
            {
                // Herhangi bir hata durumunda kullanıcıya hata mesajı gösterilir
                InfoMessages.Error();
            }
        }


        /*/ Click Event /*/
        /// Kullanıcı kayıt butonuna tıkladığında çalışır.
        /// Firebase Authentication ve Realtime Database üzerinden kullanıcı oluşturur.
        private async void SignupButton_Click(object sender, EventArgs e)
        {
            try
            {
                // İnternet bağlantısı kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (isConnected)
                {
                    // Kullanıcıdan alınan veriler
                    string email = emailTextBox.Text.Trim();
                    string password = passwordTextBox.Text.Trim();
                    string name = nameTextBox.Text.Trim();
                    string surname = surnameTextBox.Text.Trim();
                    string passwordRetry = passwordRetryTextBox.Text.Trim();

                    // Gerekli alan kontrolü
                    if (string.IsNullOrEmpty(email) ||
                        string.IsNullOrEmpty(password) ||
                        string.IsNullOrEmpty(name) ||
                        string.IsNullOrEmpty(surname))
                    {
                        MessageBox.Show("Lütfen tüm Ad, Soyad, E-posta ve Şifre alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Şifre uzunluğu kontrolü
                    if (password.Length < 6)
                    {
                        MessageBox.Show("Şifre en az 6 karakterli olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Şifre eşleşme kontrolü
                    if (password != passwordRetry)
                    {
                        MessageBox.Show("Şifreler uyuşmuyor lütfen tekrar deneyiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Firebase Authentication için HTTP istemcisi oluşturulur
                    using (var authClient = new HttpClient())
                    {
                        try
                        {
                            // Kayıt için payload hazırlanır
                            var signupPayload = new { email = email, password = password, returnSecureToken = true };
                            var signupContent = new StringContent(JsonConvert.SerializeObject(signupPayload), Encoding.UTF8, "application/json");
                            var authUrl = $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={FireBaseService.apiKey}";

                            // Firebase Authentication API'sine POST isteği gönderilir
                            var response = await authClient.PostAsync(authUrl, signupContent);
                            string responseBody = await response.Content.ReadAsStringAsync();

                            // Hata kontrolü
                            if (!response.IsSuccessStatusCode)
                            {
                                if (responseBody.Contains("EMAIL_EXISTS"))
                                {
                                    MessageBox.Show("Bu e-posta adresi zaten kayıtlı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else
                                {
                                    dynamic errorResult = JsonConvert.DeserializeObject(responseBody);
                                    string errorMessage = errorResult.error.message;
                                    InfoMessages.Error(errorMessage);
                                }
                                return;
                            }

                            // Kayıt başarılıysa userId alınır
                            dynamic result = JsonConvert.DeserializeObject(responseBody);
                            string userId = result.localId;

                            // Kullanıcı verisi oluşturulur
                            var userData = new
                            {
                                Name = name,
                                Surname = surname,
                                Email = email,
                                CreatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd")
                            };

                            // Firebase Realtime Database'e yazılır
                            SetResponse setResponse = await FireBaseService.client.SetAsync($"users/{userId}", userData);

                            // İşlem başarılıysa kullanıcı bilgilendirilir ve login ekranı açılır
                            if (setResponse.StatusCode == System.Net.HttpStatusCode.OK)
                            {
                                InfoMessages.Information();

                                LoginScreen loginScreen = new LoginScreen();
                                this.Hide();
                                loginScreen.ShowDialog();
                            }
                            else
                            {
                                MessageBox.Show($"Kayıt oluşturuldu ama veritabanına yazılamadı. Lütfen FireSharp AuthSecret ve Firebase kurallarınızı kontrol edin. Durum: {setResponse.StatusCode}", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        catch
                        {
                            // HTTP veya Firebase ile ilgili hata durumunda gösterilir
                            InfoMessages.Error();
                        }
                    }
                }
            }
            catch
            {
                // Genel hata yakalama
                InfoMessages.Error();
            }
        }

        private void LoginScreenLabel_Click(object sender, EventArgs e)
        {
            LoginScreen loginScreen = new LoginScreen();
            this.Hide();
            loginScreen.ShowDialog();
        }
    }
}