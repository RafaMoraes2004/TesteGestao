using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using System.Windows;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class PartListViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private ObservableCollection<Part> _parts;

        public PartListViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadData();
        }

        private async void LoadData()
        {
            var list = await _unitOfWork.Parts.GetAllAsync();
            Parts = new ObservableCollection<Part>(list);
        }

        [RelayCommand]
        public void NewPart() => _navigationService.NavigateTo<PartFormViewModel>();

        [RelayCommand]
        public void EditPart(Part part)
        {
            var vm = App.Current.Services.GetService(typeof(PartFormViewModel)) as PartFormViewModel;
            vm.LoadPart(part);
            _navigationService.CurrentView = vm;
        }

        // === NOVO COMANDO: APAGAR PEÇA ===
        [RelayCommand]
        public async Task DeletePart(Part part)
        {
            if (part == null) return;

            var result = MessageBox.Show($"Deseja realmente excluir a peca '{part.Name}' do estoque?",
                                         "Excluir Peca",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _unitOfWork.Parts.Remove(part);
                    await _unitOfWork.CompleteAsync();
                    Parts.Remove(part);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Erro ao excluir (Pode estar em uso numa OS): " + ex.Message);
                }
            }
        }

        [RelayCommand]
        public void Back() => _navigationService.NavigateTo<DashboardViewModel>();
    }
}