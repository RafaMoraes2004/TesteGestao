using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using AutoWorkshopPro.Domain.Enums; // Para o Status
using System.Windows;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class WorkOrderListViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private ObservableCollection<WorkOrder> _workOrders;
        [ObservableProperty] private bool _isLoading;

        public WorkOrderListViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadData();
        }

        private async void LoadData()
        {
            IsLoading = true;
            // Carrega as OS
            var list = await _unitOfWork.WorkOrders.GetAllAsync();

            // Carrega dados relacionados (Cliente/Veiculo) para exibir na tabela
            // Em um app real usariamos .Include() do EF Core, aqui faremos carga manual rapida
            foreach (var os in list)
            {
                if (os.Vehicle == null)
                {
                    os.Vehicle = await _unitOfWork.Vehicles.GetByIdAsync(os.VehicleId);
                    if (os.Vehicle != null && os.Vehicle.Client == null)
                        os.Vehicle.Client = await _unitOfWork.Clients.GetByIdAsync(os.Vehicle.ClientId);
                }
            }

            WorkOrders = new ObservableCollection<WorkOrder>(list.OrderByDescending(x => x.Id));
            IsLoading = false;
        }

        [RelayCommand]
        public void NewWorkOrder() => _navigationService.NavigateTo<WorkOrderFormViewModel>();

        [RelayCommand]
        public void EditWorkOrder(WorkOrder os)
        {
            var vm = App.Current.Services.GetService(typeof(WorkOrderFormViewModel)) as WorkOrderFormViewModel;
            vm.LoadWorkOrder(os);
            _navigationService.CurrentView = vm;
        }

        [RelayCommand]
        public void Back() => _navigationService.NavigateTo<DashboardViewModel>();
    }
}