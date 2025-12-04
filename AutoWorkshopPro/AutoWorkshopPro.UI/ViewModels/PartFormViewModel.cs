using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Xml.Linq;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class PartFormViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;
        private Part _editingEntity;

        [ObservableProperty] private string _title = "Nova Peça";
        [ObservableProperty] private string _name;
        [ObservableProperty] private string _code;
        [ObservableProperty] private string _costPriceString; // Tratamento de decimal na UI
        [ObservableProperty] private string _sellPriceString;
        [ObservableProperty] private int _stockQuantity;

        public PartFormViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
        }

        public void LoadPart(Part part)
        {
            _editingEntity = part;
            Title = "Editar Peça";
            Name = part.Name;
            Code = part.Code;
            CostPriceString = part.CostPrice.ToString("F2");
            SellPriceString = part.SellPrice.ToString("F2");
            StockQuantity = part.StockQuantity;
        }

        [RelayCommand]
        public async Task Save()
        {
            if (!decimal.TryParse(CostPriceString, out decimal cost) || !decimal.TryParse(SellPriceString, out decimal sell))
            {
                MessageBox.Show("Preços inválidos.");
                return;
            }

            if (_editingEntity == null)
            {
                var p = new Part
                {
                    Name = Name,
                    Code = Code,
                    CostPrice = cost,
                    SellPrice = sell,
                    StockQuantity = StockQuantity,
                    MinStockLevel = 5
                };
                await _unitOfWork.Parts.AddAsync(p);
            }
            else
            {
                _editingEntity.Name = Name;
                _editingEntity.Code = Code;
                _editingEntity.CostPrice = cost;
                _editingEntity.SellPrice = sell;
                _editingEntity.StockQuantity = StockQuantity;
                _unitOfWork.Parts.Update(_editingEntity);
            }

            await _unitOfWork.CompleteAsync();
            MessageBox.Show("Peça salva!");
            _navigationService.NavigateTo<PartListViewModel>();
        }

        [RelayCommand]
        public void Cancel() => _navigationService.NavigateTo<PartListViewModel>();
    }
}