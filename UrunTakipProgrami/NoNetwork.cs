using WinFormTimer = System.Windows.Forms.Timer; // Timer kullanımı için kısa isim ataması

namespace UrunTakipProgrami
{
    public partial class NoNetwork : Form
    {
        // Form içinde kullanılacak Timer nesnesini oluşturuyoruz.
        private readonly WinFormTimer networkTimer = new WinFormTimer();

        public NoNetwork()
        {
            InitializeComponent();

            // Timer nesnesinin kaç milisaniyede bir çalışacağını ayarlıyoruz.
            networkTimer.Interval = 1000;

            // Timer çalıştığında her seferinde Start metodunu tetikleyecek.
            networkTimer.Tick += Start;

            // Timer'ı başlatıyoruz; artık 5 saniyede bir Start metodu çalışacak.
            networkTimer.Start();
        }

        private void appExitButton_Click(object sender, EventArgs e)
        {
            // Kullanıcı çıkış butonuna bastığında tüm uygulamayı kapatıyoruz.
            Application.Exit();
        }

        private async void networkAgainButton_Click(object sender, EventArgs e)
        {
            // Kullanıcı "Tekrar Dene" butonuna bastığında internet bağlantısını kontrol ediyoruz.
            bool IsConnected = await NetworkConnection.IsConnectedAsync();

            // Eğer internet bağlıysa NoNetwork formunu kapatıyoruz.
            if (IsConnected)
                this.Close();
        }

        // Timer veya manuel kontrol için internet durumunu kontrol eden metod
        private async Task checkControl()
        {
            // NetworkConnection sınıfından internet bağlantısı kontrolünü çağırıyoruz.
            bool IsConnected = await NetworkConnection.IsConnectedAsync();

            // Eğer internet bağlıysa formu kapatıyoruz, bağlı değilse form açık kalacak.
            if (IsConnected)
                this.Close();
        }

        private async void Start(object sender, EventArgs e)
        {
            // Timer her çalıştığında checkControl metodunu çağırarak interneti kontrol ediyoruz.
            await checkControl();
        }
    }
}
