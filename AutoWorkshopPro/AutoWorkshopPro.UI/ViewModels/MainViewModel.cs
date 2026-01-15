using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.UI.Services;
using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.Infrastructure.Services;
using System.ComponentModel;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _pageTitle = "Bem-vindo";

        [ObservableProperty]
        private bool _isMenuVisible = false;

        // Propriedades de Controle de Acesso (ACL)
        [ObservableProperty]
        private UserRole _currentUserRole = UserRole.Recepcao;

        [ObservableProperty]
        private string _currentUsername = "";

        public INavigationService NavigationService => _navigationService;

        public MainViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            _navigationService.PropertyChanged += OnNavigationChanged;
            Logout();
        }

        private void OnNavigationChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(INavigationService.CurrentView))
            {
                if (_navigationService.CurrentView is LoginViewModel)
                {
                    IsMenuVisible = false;
                    PageTitle = "Acesso ao Sistema";
                }
                else
                {
                    IsMenuVisible = true;
                    UpdateUserInfo();
                    if (PageTitle == "Acesso ao Sistema") PageTitle = "Visão Geral";
                }
            }
        }

        private void UpdateUserInfo()
        {
            var session = SessionService.Instance;
            CurrentUserRole = session.CurrentRole;
            CurrentUsername = session.CurrentUser?.FullName ?? "Usuário";
        }

        // Comandos de Navegação (verificam permissões automaticamente via Binding no XAML)
        [RelayCommand]
        public void NavigateToDashboard()
        {
            PageTitle = "Visão Geral";
            _navigationService.NavigateTo<DashboardViewModel>();
        }

        [RelayCommand]
        public void NavigateToWorkOrders()
        {
            PageTitle = "Ordens de Serviço";
            _navigationService.NavigateTo<WorkOrderListViewModel>();
        }

        [RelayCommand]
        public void NavigateToClients()
        {
            PageTitle = "Gestão de Clientes";
            _navigationService.NavigateTo<ClientListViewModel>();
        }

        [RelayCommand]
        public void NavigateToVehicles()
        {
            PageTitle = "Frota e Veículos";
            _navigationService.NavigateTo<VehicleListViewModel>();
        }

        [RelayCommand]
        public void NavigateToParts()
        {
            PageTitle = "Estoque de Peças";
            _navigationService.NavigateTo<PartListViewModel>();
        }

        [RelayCommand]
        public void NavigateToServices()
        {
            PageTitle = "Catálogo de Serviços";
            _navigationService.NavigateTo<ServiceListViewModel>();
        }

        [RelayCommand]
        public void NavigateToReports()
        {
            PageTitle = "Relatórios Financeiros";
            _navigationService.NavigateTo<ReportsViewModel>();
        }

        [RelayCommand]
        public void NavigateToUsers()
        {
            PageTitle = "Gerenciamento de Usuarios";
            _navigationService.NavigateTo<UserListViewModel>();
        }

        [RelayCommand]
        public void Logout()
        {
            SessionService.Instance.ClearSession();
            CurrentUserRole = UserRole.Recepcao;
            CurrentUsername = "";
            _navigationService.NavigateTo<LoginViewModel>();
        }
    }
}