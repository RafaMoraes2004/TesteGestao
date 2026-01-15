using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using System.Windows;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class ServiceListViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private ObservableCollection<Service> _services;

        public ServiceListViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadData();
        }

        private async void LoadData()
        {
            var list = await _unitOfWork.Services.GetAllAsync();
            Services = new ObservableCollection<Service>(list);
        }

        [RelayCommand]
        public void NewService() => _navigationService.NavigateTo<ServiceFormViewModel>();

        [RelayCommand]
        public void EditService(Service service)
        {
            var vm = App.Current.Services.GetService(typeof(ServiceFormViewModel)) as ServiceFormViewModel;
            vm.LoadService(service);
            _navigationService.CurrentView = vm;
        }

        [RelayCommand]
        public async Task DeleteService(Service service)
        {
            if (service == null) return;

            var result = MessageBox.Show(
                $"Deseja realmente excluir o servico '{service.Description}'?",
                "Excluir Servico",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _unitOfWork.Services.Remove(service);
                    await _unitOfWork.CompleteAsync();
                    Services.Remove(service);
                    MessageBox.Show("Servico excluido com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Erro ao excluir (talvez esteja em uso em alguma OS): " + ex.Message,
                        "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        public void Back() => _navigationService.NavigateTo<DashboardViewModel>();
    }
}