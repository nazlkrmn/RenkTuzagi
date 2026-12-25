using RenkTuzagi.Forms;
using RenkTuzagi.Services;

namespace RenkTuzagi;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            DatabaseService.Initialize();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "Uygulama veritabanını hazırlarken bir hata oluştu.\n\n" + exception.Message,
                "Başlatma hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new LoginForm());
    }
}
