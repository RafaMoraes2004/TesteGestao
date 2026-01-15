using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using System.Windows;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class ServiceFormViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;
        private Service _editingEntity;

        [ObservableProperty] private string _title = "Novo Servico";
        [ObservableProperty] private string _description;
        [ObservableProperty] private string _basePriceString;

        public ServiceFormViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
        }

        public void LoadService(Service service)
        {
            _editingEntity = service;
            Title = "Editar Servico";
            Description = service.Description;
            BasePriceString = service.BasePrice.ToString("F2");
        }

        [RelayCommand]
        public async Task Save()
        {
            if (!decimal.TryParse(BasePriceString, out decimal price))
            {
                MessageBox.Show("Preco invalido.");
                return;
            }

            if (_editingEntity == null)
            {
                var s = new Service { Description = Description, BasePrice = price };
                await _unitOfWork.Services.AddAsync(s);
            }
            else
            {
                _editingEntity.Description = Description;
                _editingEntity.BasePrice = price;
                _unitOfWork.Services.Update(_editingEntity);
            }

            await _unitOfWork.CompleteAsync();
            MessageBox.Show("Servico salvo!");
            _navigationService.NavigateTo<ServiceListViewModel>();
        }

        [RelayCommand]
        public void Cancel() => _navigationService.NavigateTo<ServiceListViewModel>();
    }
}