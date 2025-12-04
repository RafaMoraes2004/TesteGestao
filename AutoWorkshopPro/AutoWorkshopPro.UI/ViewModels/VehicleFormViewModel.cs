using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class VehicleFormViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;
        private Vehicle _editingEntity;

        [ObservableProperty] private string _title = "Novo Veículo";
        [ObservableProperty] private string _brand;
        [ObservableProperty] private string _model;
        [ObservableProperty] private string _plate;
        [ObservableProperty] private string _color;
        [ObservableProperty] private int _year = DateTime.Now.Year;

        // Seleção de Cliente
        [ObservableProperty] private ObservableCollection<Client> _clients;
        [ObservableProperty] private Client _selectedClient;

        public VehicleFormViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadClients();
        }

        private async void LoadClients()
        {
            var list = await _unitOfWork.Clients.GetAllAsync();
            Clients = new ObservableCollection<Client>(list);
        }

        public void LoadVehicle(Vehicle vehicle)
        {
            _editingEntity = vehicle;
            Title = "Editar Veículo";
            Brand = vehicle.Brand;
            Model = vehicle.Model;
            Plate = vehicle.Plate;
            Color = vehicle.Color;
            Year = vehicle.Year;

            if (Clients != null)
                SelectedClient = Clients.FirstOrDefault(c => c.Id == vehicle.ClientId);
        }

        [RelayCommand]
        public async Task Save()
        {
            if (SelectedClient == null)
            {
                MessageBox.Show("Selecione um Cliente (Dono do veículo).");
                return;
            }
            if (string.IsNullOrWhiteSpace(Model) || string.IsNullOrWhiteSpace(Plate))
            {
                MessageBox.Show("Modelo e Placa são obrigatórios.");
                return;
            }

            if (_editingEntity == null)
            {
                var newVehicle = new Vehicle
                {
                    ClientId = SelectedClient.Id,
                    Brand = Brand ?? "",
                    Model = Model,
                    Plate = Plate.ToUpper(),
                    Color = Color ?? "",
                    Year = Year
                };
                await _unitOfWork.Vehicles.AddAsync(newVehicle);
            }
            else
            {
                _editingEntity.ClientId = SelectedClient.Id;
                _editingEntity.Brand = Brand;
                _editingEntity.Model = Model;
                _editingEntity.Plate = Plate.ToUpper();
                _editingEntity.Color = Color;
                _editingEntity.Year = Year;
                _unitOfWork.Vehicles.Update(_editingEntity);
            }

            await _unitOfWork.CompleteAsync();
            MessageBox.Show("Veículo salvo!");
            _navigationService.NavigateTo<VehicleListViewModel>();
        }

        [RelayCommand]
        public void Cancel() => _navigationService.NavigateTo<VehicleListViewModel>();
    }
}