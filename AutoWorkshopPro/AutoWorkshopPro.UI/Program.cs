using System;
using System.Windows;

namespace AutoWorkshopPro.UI
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            try
            {
                var app = new App();
                app.Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERRO FATAL:\n{ex.ToString()}", "CRASH REPORT", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}