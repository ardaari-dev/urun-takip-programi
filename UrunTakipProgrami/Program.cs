using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunTakipProgrami
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls13;
            RunApp().GetAwaiter().GetResult();
        }

        static async Task RunApp()
        {
            try
            {
                if (!LicenseManager.HasLocalLicense())
                {
                    Application.Run(new LicenseActivateForm());
                    return;
                }

                var licenseResult = LicenseManager.ValidateAsync().GetAwaiter().GetResult();


                if (licenseResult != LicenseResult.Valid)
                {
                    Application.Run(new LicenseActivateForm());
                    return;
                }

                if (Properties.Settings.Default.RememberMe &&
                    !string.IsNullOrEmpty(Properties.Settings.Default.RefreshToken))
                {
                    UserInformation.userId = Properties.Settings.Default.UserId;
                    UserInformation.idToken = "";
                    Application.Run(new MainScreen());
                }
                else
                {
                    Application.Run(new LoginScreen());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Bir hata ile karþýlaþýldý:\n" + ex.Message,
                    "Uyarý",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
