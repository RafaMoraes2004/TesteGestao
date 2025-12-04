using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.UI.Services;
using System.Windows;
using System.Linq;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class WorkOrderFormViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;
        private WorkOrder _editingEntity;

        [ObservableProperty] private string _title = "Nova Ordem de Serviço";
        [ObservableProperty] private string _observations;
        [ObservableProperty] private string _defectReported;
        [ObservableProperty] private decimal _discount;
        [ObservableProperty] private decimal _totalAmount;
        [ObservableProperty] private string _statusDisplay;
        [ObservableProperty] private bool _isFinalized;

        // Seleção de Cliente e Veículo
        [ObservableProperty] private ObservableCollection<Client> _clients;
        [ObservableProperty] private Client _selectedClient;
        [ObservableProperty] private ObservableCollection<Vehicle> _vehicles;
        [ObservableProperty] private Vehicle _selectedVehicle;

        // Listas de Itens da OS
        [ObservableProperty] private ObservableCollection<WorkOrderPart> _addedParts = new();
        [ObservableProperty] private ObservableCollection<WorkOrderService> _addedServices = new();

        // Seleção para adicionar itens
        [ObservableProperty] private ObservableCollection<Part> _availableParts;
        [ObservableProperty] private Part _selectedPartToAdd;
        [ObservableProperty] private int _quantityToAdd = 1;

        [ObservableProperty] private ObservableCollection<Service> _availableServices;
        [ObservableProperty] private Service _selectedServiceToAdd;

        public WorkOrderFormViewModel(IUnitOfWork unitOfWork, INavigationService navigationService)
        {
            _unitOfWork = unitOfWork;
            _navigationService = navigationService;
            LoadInitialData();
        }

        private async void LoadInitialData()
        {
            var clients = await _unitOfWork.Clients.GetAllAsync();
            Clients = new ObservableCollection<Client>(clients);

            var parts = await _unitOfWork.Parts.GetAllAsync();
            AvailableParts = new ObservableCollection<Part>(parts);

            var services = await _unitOfWork.Services.GetAllAsync();
            AvailableServices = new ObservableCollection<Service>(services);
        }

        // Quando seleciona cliente, carrega os veículos dele
        async partial void OnSelectedClientChanged(Client value)
        {
            if (value != null)
            {
                var allVehicles = await _unitOfWork.Vehicles.FindAsync(v => v.ClientId == value.Id);
                Vehicles = new ObservableCollection<Vehicle>(allVehicles);
            }
            else
            {
                Vehicles = new ObservableCollection<Vehicle>();
            }
        }

        public async void LoadWorkOrder(WorkOrder os)
        {
            _editingEntity = os;
            Title = $"Editar OS #{os.Id}";
            Observations = os.Observations;
            DefectReported = os.DefectReported;
            Discount = os.Discount;
            IsFinalized = os.Status == WorkOrderStatus.Finished || os.Status == WorkOrderStatus.Canceled;
            StatusDisplay = os.Status.ToString();

            // Carrega cliente e veículo
            if (os.VehicleId > 0)
            {
                var vehicle = await _unitOfWork.Vehicles.GetByIdAsync(os.VehicleId);
                if (vehicle != null)
                {
                    SelectedClient = Clients.FirstOrDefault(c => c.Id == vehicle.ClientId);
                    SelectedVehicle = Vehicles.FirstOrDefault(v => v.Id == vehicle.Id);
                }
            }

            // Carrega itens (Simulação de Include manual pois estamos usando Repo Genérico)
            // Em produção usaria _context.WorkOrders.Include(x => x.Parts)...
            // Aqui vamos assumir que não carregou e deixar vazio ou carregar manualmente se necessário
            // Para simplificar este exemplo, itens só aparecem se adicionados agora ou se implementarmos o Load específico.

            RecalculateTotal();
        }

        [RelayCommand]
        public void AddPart()
        {
            if (SelectedPartToAdd == null) return;
            if (QuantityToAdd <= 0) return;

            // Verifica estoque visualmente (validação real ao salvar)
            if (SelectedPartToAdd.StockQuantity < QuantityToAdd)
            {
                MessageBox.Show($"Estoque insuficiente! Disponível: {SelectedPartToAdd.StockQuantity}");
                return;
            }

            var item = new WorkOrderPart
            {
                PartId = SelectedPartToAdd.Id,
                Part = SelectedPartToAdd,
                Quantity = QuantityToAdd,
                UnitPrice = SelectedPartToAdd.SellPrice
            };

            AddedParts.Add(item);
            RecalculateTotal();
            MessageBox.Show("Peça adicionada!");
        }

        [RelayCommand]
        public void AddService()
        {
            if (SelectedServiceToAdd == null) return;

            var item = new WorkOrderService
            {
                ServiceId = SelectedServiceToAdd.Id,
                Service = SelectedServiceToAdd,
                Price = SelectedServiceToAdd.BasePrice,
                MechanicNotes = ""
            };

            AddedServices.Add(item);
            RecalculateTotal();
            MessageBox.Show("Serviço adicionado!");
        }

        [RelayCommand]
        public void RemovePart(WorkOrderPart part)
        {
            AddedParts.Remove(part);
            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            decimal totalParts = AddedParts.Sum(p => p.TotalValue);
            decimal totalServices = AddedServices.Sum(s => s.Price);
            TotalAmount = (totalParts + totalServices) - Discount;
            if (TotalAmount < 0) TotalAmount = 0;
        }

        partial void OnDiscountChanged(decimal value) => RecalculateTotal();

        [RelayCommand]
        public async Task Save(string status)
        {
            if (SelectedVehicle == null) { MessageBox.Show("Selecione um Veículo."); return; }
            if (IsFinalized) { MessageBox.Show("OS já finalizada não pode ser alterada."); return; }

            bool isFinishing = status == "Finished";

            // Cria ou Atualiza Objeto
            if (_editingEntity == null)
            {
                _editingEntity = new WorkOrder();
                await _unitOfWork.WorkOrders.AddAsync(_editingEntity);
            }

            _editingEntity.VehicleId = SelectedVehicle.Id;
            _editingEntity.DefectReported = DefectReported ?? "";
            _editingEntity.Observations = Observations ?? "";
            _editingEntity.Discount = Discount;

            if (isFinishing)
            {
                _editingEntity.Status = WorkOrderStatus.Finished;
                _editingEntity.FinishedDate = DateTime.Now;

                // BAIXA DE ESTOQUE
                foreach (var item in AddedParts)
                {
                    var partInDb = await _unitOfWork.Parts.GetByIdAsync(item.PartId);
                    if (partInDb != null)
                    {
                        partInDb.DebitStock(item.Quantity);
                        _unitOfWork.Parts.Update(partInDb);
                    }
                }
            }
            else
            {
                _editingEntity.Status = WorkOrderStatus.InProgress;
            }

            _editingEntity.CalculateTotal(); // Atualiza total na entidade

            // Salva itens (Simplificação: não estamos gerenciando update de itens existentes, apenas novos para este exemplo MVP)
            // Em produção, precisaria comparar lista atual com lista do banco.
            _editingEntity.Parts = AddedParts.ToList();
            _editingEntity.Services = AddedServices.ToList();

            await _unitOfWork.CompleteAsync();

            MessageBox.Show(isFinishing ? "OS Finalizada e Estoque Baixado!" : "OS Salva com sucesso!");
            _navigationService.NavigateTo<WorkOrderListViewModel>();
        }

        [RelayCommand]
        public void Cancel() => _navigationService.NavigateTo<WorkOrderListViewModel>();
    }
}