using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;

namespace UrunTakipProgrami
{
    public partial class LoginScreen : Form
    {
        public LoginScreen()
        {
            InitializeComponent();
        }

        /* ============================
           LOGIN BUTTON
        ============================ */
        private async void LoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                // 🌐 İnternet kontrolü
                bool isConnected = await NetworkConnection.IsConnectedAsync();
                if (!isConnected)
                {
                    InfoMessages.Error("İnternet bağlantısı yok.");
                    return;
                }

                string email = emailTextBox.Text.Trim();
                string password = passwordTextBox.Text.Trim();

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show(
                        "Lütfen e-posta ve şifre giriniz.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                using (var client = new HttpClient())
                {
                    // 🔐 Firebase Login Payload
                    var loginPayload = new
                    {
                        email = email,
                        password = password,
                        returnSecureToken = true
                    };

                    var loginContent = new StringContent(
                        JsonConvert.SerializeObject(loginPayload),
                        Encoding.UTF8,
                        "application/json");

                    string authUrl =
                        $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={FireBaseService.apiKey}";

                    var response = await client.PostAsync(authUrl, loginContent);
                    string responseBody = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        var error = JObject.Parse(responseBody)["error"]["message"].ToString();

                        switch (error)
                        {
                            case "EMAIL_NOT_FOUND":
                                InfoMessages.Error("E-posta bulunamadı!");
                                break;
                            case "INVALID_PASSWORD":
                                InfoMessages.Error("Şifre yanlış!");
                                break;
                            case "USER_DISABLED":
                                InfoMessages.Error("Kullanıcı devre dışı!");
                                break;
                            default:
                                InfoMessages.Error("Giriş yapılamadı: " + error);
                                break;
                        }
                        return;
                    }

                    // ✅ LOGIN OK
                    dynamic result = JsonConvert.DeserializeObject(responseBody);

                    string userId = result.localId;
                    string idToken = result.idToken;
                    string refreshToken = result.refreshToken;

                    // 💾 Remember Me
                    if (rememberMeCheckBox.Checked)
                    {
                        Properties.Settings.Default.RememberMe = true;
                        Properties.Settings.Default.UserId = userId;
                        Properties.Settings.Default.RefreshToken = refreshToken;
                    }
                    else
                    {
                        Properties.Settings.Default.RememberMe = false;
                        Properties.Settings.Default.UserId = "";
                        Properties.Settings.Default.RefreshToken = "";
                    }
                    Properties.Settings.Default.Save();

                    UserInformation.userId = userId;
                    UserInformation.idToken = idToken;

                    // 🔐 LİSANS DOĞRULAMA (EN ÖNEMLİ KISIM)
                    var licenseResult = await LicenseManager.ValidateAsync();

                    if (licenseResult != LicenseResult.Valid)
                    {
                        MessageBox.Show(
                            "Lisans geçersiz, süresi dolmuş veya başka bir cihazda kullanılıyor.",
                            "Lisans Hatası",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        LicenseActivateForm licenseActivateForm = new LicenseActivateForm();
                        this.Hide();
                        licenseActivateForm.ShowDialog();
                        return;
                    }

                    // 🚀 MAINSCREEN
                    MainScreen mainScreen = new MainScreen();
                    this.Hide();
                    mainScreen.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                InfoMessages.Error(ex.Message);
            }
        }

        /* ============================
           SIGN UP
        ============================ */
        private void SignupScreenLabel_Click(object sender, EventArgs e)
        {
            SignupScreen signupScreen = new SignupScreen();
            this.Hide();
            signupScreen.ShowDialog();
        }

        /* ============================
           FORGOT PASSWORD
        ============================ */
        private async void isForgetPasswordLabel_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(emailTextBox.Text))
                {
                    MessageBox.Show(
                        "Lütfen e-posta adresinizi giriniz.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                await FireBaseService.SendPasswordResetEmail(emailTextBox.Text);
                MessageBox.Show(
                    "Şifre sıfırlama maili gönderildi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                InfoMessages.Error(ex.Message);
            }
        }

        /* ============================
           FORM LOAD
        ============================ */
        private async void LoginScreen_Load(object sender, EventArgs e)
        {
            // Önce local lisans var mı bakılır
            var local = LicenseManager.ReadLocal();
            if (local == null)
                return;

            // Firebase'den lisans bilgileri çekilir
            var response =
                await FireBaseService.client.GetAsync($"licenses/key/{local.LicenseKey}");

            if (response == null || response.Body == "null")
                return;

            dynamic lic = JsonConvert.DeserializeObject<dynamic>(response.Body);

            emailTextBox.Text = lic.email;

            await NetworkConnection.checkControl();
            await LicenseControl.checkControl();
        }
    }
}
