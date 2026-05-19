using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UrunTakipProgrami.Side_Pages.Stock_Screen;

namespace UrunTakipProgrami
{
    public partial class WorkspaceLoginScreen : Form
    {
        public WorkspaceLoginScreen()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, EventArgs e)
        {
            bool isConnected = await NetworkConnection.IsConnectedAsync();
            if (!isConnected)
            {
                MessageBox.Show("İnternet bağlantısı yok.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string workspace = workspaceNameTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            if (string.IsNullOrEmpty(workspace) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sanitizedEmail = email.Replace(".", ",");

            try
            {
                // 1️⃣ WORKSPACE VAR MI
                var workspaceResponse = await FireBaseService.client
                    .GetAsync($"licenses/workspace/{workspace}");

                if (workspaceResponse.Body == "null")
                {
                    MessageBox.Show("Workspace bulunamadı.", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2️⃣ PERSONEL VAR MI
                var staffResponse = await FireBaseService.client
                    .GetAsync($"licenses/workspace/{workspace}/staff/{sanitizedEmail}");

                if (staffResponse.Body == "null")
                {
                    MessageBox.Show("Bu kullanıcı workspace içinde yok.", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                dynamic staffData =
                    JsonConvert.DeserializeObject<dynamic>(staffResponse.Body);

                string permission = staffData.permission;

                // 3️⃣ ADMIN → FIREBASE AUTH (HTTP)
                if (permission == "ADMIN")
                {
                    using (var client = new HttpClient())
                    {
                        var loginPayload = new
                        {
                            email = email,
                            password = password,
                            returnSecureToken = true
                        };

                        var content = new StringContent(
                            JsonConvert.SerializeObject(loginPayload),
                            Encoding.UTF8,
                            "application/json");

                        string loginUrl =
                            $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={FireBaseService.apiKey}";

                        var response = await client.PostAsync(loginUrl, content);
                        string responseBody = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Admin giriş bilgileri hatalı.",
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    MainScreen main = new MainScreen();
                    main.Show();
                    this.Hide();
                    return;
                }

                // 4️⃣ NORMAL PERSONEL → REALTIME DB
                string dbPassword = staffData.password;

                if (dbPassword == password)
                {
                    MainScreen main = new MainScreen();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı şifre.", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giriş sırasında hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string workspace = "pixelenvanter"; // İstersen textbox'tan al

                var user1 = new
                {
                    password = "123456",
                    permission = "USER"
                };

                var user2 = new
                {
                    password = "654321",
                    permission = "USER"
                };

                await FireBaseService.client
                    .SetAsync($"licenses/workspace/{workspace}/staff/user1@gmail,com", user1);

                await FireBaseService.client
                    .SetAsync($"licenses/workspace/{workspace}/staff/user2@gmail,com", user2);

                MessageBox.Show("2 adet normal personel başarıyla eklendi ✅",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
