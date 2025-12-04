using System.Windows;
using AutoWorkshopPro.UI.ViewModels;

namespace AutoWorkshopPro.UI
{
    public partial class MainWindow : Window
    {
        // O construtor OBRIGA a passar o ViewModel.
        // Se o App.xaml tentar abrir essa janela sozinho, ele falha porque não tem esse parâmetro.
        // Por isso removemos o StartupUri no passo anterior.
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}