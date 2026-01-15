using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using System.Windows;
using System.Linq;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class VehicleListViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private ObservableCollection<Vehicle> _vehicles;
        [ObservableProperty] private bool _isLoading;

        public VehicleListViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadData();
        }

        private async void LoadData()
        {
            IsLoading = true;
            // CORREÇÃO: Busca apenas veículos ATIVOS
            var list = await _unitOfWork.Vehicles.FindAsync(v => v.IsActive);

            foreach (var v in list)
            {
                if (v.Client == null)
                    v.Client = await _unitOfWork.Clients.GetByIdAsync(v.ClientId);
            }

            Vehicles = new ObservableCollection<Vehicle>(list);
            IsLoading = false;
        }

        [RelayCommand]
        public void NewVehicle() => _navigationService.NavigateTo<VehicleFormViewModel>();

        [RelayCommand]
        public void EditVehicle(Vehicle vehicle)
        {
            var vm = App.Current.Services.GetService(typeof(VehicleFormViewModel)) as VehicleFormViewModel;
            vm.LoadVehicle(vehicle);
            _navigationService.CurrentView = vm;
        }

        [RelayCommand]
        public async Task DeleteVehicle(Vehicle vehicle)
        {
            if (vehicle == null) return;

            var result = MessageBox.Show($"Deseja remover o veiculo '{vehicle.Model}'?\nO historico deste carro sera preservado.",
                                         "Excluir Veiculo",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // CORREÇÃO: SOFT DELETE
                    vehicle.IsActive = false;
                    _unitOfWork.Vehicles.Update(vehicle);
                    await _unitOfWork.CompleteAsync();

                    Vehicles.Remove(vehicle);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        [RelayCommand]
        public void Back() => _navigationService.NavigateTo<DashboardViewModel>();
    }
}