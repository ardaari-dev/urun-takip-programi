namespace UrunTakipProgrami
{
    public static class InfoMessages
    {
        public static void Information()
        {
            MessageBox.Show("İşlem başarıyla tamamlandı.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Error(string ex = "")
        {
            if(ex == null || string.IsNullOrEmpty(ex))
                MessageBox.Show("Bir hata ile karşılaşıldı. Lütfen tekrar deneyiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if(ex != null || !string.IsNullOrEmpty(ex))
                MessageBox.Show("Bir hata ile karşılaşıldı. Lütfen tekrar deneyiniz. Hata Kodu: " + ex, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
