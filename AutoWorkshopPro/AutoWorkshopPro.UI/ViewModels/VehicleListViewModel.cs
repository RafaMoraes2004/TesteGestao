using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using System.Windows;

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
            // Carrega veículos incluindo os dados do Cliente (Join)
            // Nota: O Repository genérico não faz Include automático. 
            // Para simplificar, vamos carregar e o EF Core 8 com Lazy Loading (se ativo) ou correção manual resolve.
            // Aqui carregaremos a lista simples.
            var list = await _unitOfWork.Vehicles.GetAllAsync();

            // Pequeno truque para carregar nomes dos clientes se Lazy Loading não estiver ativo:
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
        public void Back() => _navigationService.NavigateTo<DashboardViewModel>();
    }
}