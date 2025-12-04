using System;
using System.Windows;

namespace AutoWorkshopPro.UI
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            // TESTE DE VIDA 1
            MessageBox.Show("O PROGRAMA INICIOU! (Passo 1)", "Debug", MessageBoxButton.OK, MessageBoxImage.Information);

            try
            {
                var app = new App();

                // TESTE DE VIDA 2
                MessageBox.Show("O APP FOI CRIADO! VOU CARREGAR O XAML... (Passo 2)", "Debug", MessageBoxButton.OK, MessageBoxImage.Information);

                app.InitializeComponent();

                // TESTE DE VIDA 3
                MessageBox.Show("XAML CARREGADO! VOU RODAR... (Passo 3)", "Debug", MessageBoxButton.OK, MessageBoxImage.Information);

                app.Run();
            }
            catch (Exception ex)
            {
                // SE DEU ERRO, AQUI ESTÁ ELE
                MessageBox.Show($"ERRO FATAL:\n{ex.ToString()}", "CRASH REPORT", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}