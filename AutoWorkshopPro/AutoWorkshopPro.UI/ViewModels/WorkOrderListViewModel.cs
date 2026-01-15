using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using System.Windows;
using System.Linq;
using System.Threading.Tasks;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class WorkOrderListViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private ObservableCollection<WorkOrder> _workOrders = new();
        [ObservableProperty] private bool _isLoading;

        // Filtros (se já tiver essas props, mantenha)
        [ObservableProperty] private string _searchText = "";
        [ObservableProperty] private string _selectedStatusFilter;
        [ObservableProperty] private string _selectedPeriodFilter;
        public ObservableCollection<string> StatusFilters { get; } = new();
        public ObservableCollection<string> PeriodFilters { get; } = new();

        public WorkOrderListViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                IsLoading = true;
                var list = await _unitOfWork.WorkOrders.GetAllAsync();

                // Carrega relacionamentos básicos para exibir na grid
                foreach (var os in list)
                {
                    if (os.Vehicle == null && os.VehicleId > 0)
                    {
                        os.Vehicle = await _unitOfWork.Vehicles.GetByIdAsync(os.VehicleId);

                        if (os.Vehicle != null && os.Vehicle.Client == null)
                        {
                            os.Vehicle.Client = await _unitOfWork.Clients.GetByIdAsync(os.Vehicle.ClientId);
                        }
                    }
                }

                WorkOrders = new ObservableCollection<WorkOrder>(list.OrderByDescending(x => x.Id));
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao carregar OS: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void NewWorkOrder() => _navigationService.NavigateTo<WorkOrderFormViewModel>();

        [RelayCommand]
        public void EditWorkOrder(WorkOrder os)
        {
            if (os == null) return;

            var vm = App.Current.Services.GetService(typeof(WorkOrderFormViewModel)) as WorkOrderFormViewModel;
            vm?.LoadWorkOrder(os);
            _navigationService.CurrentView = vm;
        }

        [RelayCommand]
        public void ViewDetails(WorkOrder os)
        {
            EditWorkOrder(os);
        }

        [RelayCommand]
        public async Task DeleteWorkOrder(WorkOrder os)
        {
            if (os == null) return;

            var result = MessageBox.Show(
                $"Deseja realmente excluir a OS #{os.Id}?",
                "Excluir Ordem de Servico",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                IsLoading = true;

                var parts = await _unitOfWork.WorkOrderParts.FindAsync(p => p.WorkOrderId == os.Id);
                foreach (var p in parts)
                    _unitOfWork.WorkOrderParts.Remove(p);

                var services = await _unitOfWork.WorkOrderServices.FindAsync(s => s.WorkOrderId == os.Id);
                foreach (var s in services)
                    _unitOfWork.WorkOrderServices.Remove(s);

                _unitOfWork.WorkOrders.Remove(os);
                await _unitOfWork.CompleteAsync();

                WorkOrders.Remove(os);
                MessageBox.Show("Ordem de servico excluida com sucesso!", "Sucesso",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao excluir OS: {ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public async Task PrintWorkOrder(WorkOrder os)
        {
            if (os == null) return;

            try
            {
                IsLoading = true;

                var dbParts = await _unitOfWork.WorkOrderParts.FindAsync(x => x.WorkOrderId == os.Id);
                foreach (var wp in dbParts)
                {
                    wp.Part = await _unitOfWork.Parts.GetByIdAsync(wp.PartId);
                }
                os.Parts = dbParts.ToList();

                var dbServices = await _unitOfWork.WorkOrderServices.FindAsync(x => x.WorkOrderId == os.Id);
                foreach (var ws in dbServices)
                {
                    ws.Service = await _unitOfWork.Services.GetByIdAsync(ws.ServiceId);
                }
                os.Services = dbServices.ToList();

                if (os.Vehicle == null && os.VehicleId > 0)
                {
                    os.Vehicle = await _unitOfWork.Vehicles.GetByIdAsync(os.VehicleId);
                    if (os.Vehicle != null)
                        os.Vehicle.Client = await _unitOfWork.Clients.GetByIdAsync(os.Vehicle.ClientId);
                }

                string filename = $"Recibo_OS_{os.Id}.pdf";
                PdfGenerator.GenerateReceipt(os, filename);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao gerar impressao: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void ClearFilters()
        {
            SearchText = "";
            SelectedStatusFilter = null;
            SelectedPeriodFilter = null;
            LoadData();
        }

        [RelayCommand]
        public void Back() => _navigationService.NavigateTo<DashboardViewModel>();
    }
}