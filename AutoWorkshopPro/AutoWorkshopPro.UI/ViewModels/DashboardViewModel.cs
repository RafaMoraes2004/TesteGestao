using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.UI.Services;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _welcomeMessage = "Bem-vindo ao AutoWorkshop Pro";

        public DashboardViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        [RelayCommand]
        public void Logout() => _navigationService.NavigateTo<LoginViewModel>();

        [RelayCommand]
        public void OpenClients() => _navigationService.NavigateTo<ClientListViewModel>();

        [RelayCommand]
        public void OpenVehicles() => _navigationService.NavigateTo<VehicleListViewModel>();

        [RelayCommand]
        public void OpenParts() => _navigationService.NavigateTo<PartListViewModel>();

        // COMANDO NOVO PARA ABRIR OS
        [RelayCommand]
        public void OpenWorkOrders() => _navigationService.NavigateTo<WorkOrderListViewModel>();
    }
}