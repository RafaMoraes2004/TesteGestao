using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoWorkshopPro.Domain.Entities;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.UI.Services;
using System.Windows;
using System.Linq;
using System.IO;
using System;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class WorkOrderFormViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INavigationService _navigationService;
        private WorkOrder _editingEntity;

        [ObservableProperty] private string _title = "Nova Ordem de Servico";
        [ObservableProperty] private string _observations;
        [ObservableProperty] private string _defectReported;
        [ObservableProperty] private decimal _discount;
        [ObservableProperty] private decimal _totalAmount;
        [ObservableProperty] private string _statusDisplay;
        [ObservableProperty] private bool _isFinalized;

        [ObservableProperty] private ObservableCollection<Client> _clients;
        [ObservableProperty] private Client _selectedClient;
        [ObservableProperty] private ObservableCollection<Vehicle> _vehicles;
        [ObservableProperty] private Vehicle _selectedVehicle;

        [ObservableProperty] private ObservableCollection<WorkOrderPart> _addedParts = new();
        [ObservableProperty] private ObservableCollection<WorkOrderService> _addedServices = new();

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

            if (os.VehicleId > 0)
            {
                var vehicle = await _unitOfWork.Vehicles.GetByIdAsync(os.VehicleId);
                if (vehicle != null)
                {
                    SelectedClient = Clients.FirstOrDefault(c => c.Id == vehicle.ClientId);
                    SelectedVehicle = Vehicles.FirstOrDefault(v => v.Id == vehicle.Id);
                }
            }

            var dbParts = await _unitOfWork.WorkOrderParts.FindAsync(x => x.WorkOrderId == os.Id);
            foreach (var wp in dbParts)
            {
                wp.Part = await _unitOfWork.Parts.GetByIdAsync(wp.PartId);
            }
            AddedParts = new ObservableCollection<WorkOrderPart>(dbParts);

            var dbServices = await _unitOfWork.WorkOrderServices.FindAsync(x => x.WorkOrderId == os.Id);
            foreach (var ws in dbServices)
            {
                ws.Service = await _unitOfWork.Services.GetByIdAsync(ws.ServiceId);
            }
            AddedServices = new ObservableCollection<WorkOrderService>(dbServices);

            RecalculateTotal();
        }

        [RelayCommand]
        public void AddPart()
        {
            if (SelectedPartToAdd == null) return;
            if (QuantityToAdd <= 0) return;

            var item = new WorkOrderPart
            {
                PartId = SelectedPartToAdd.Id,
                Part = SelectedPartToAdd,
                Quantity = QuantityToAdd,
                UnitPrice = SelectedPartToAdd.SellPrice
            };

            AddedParts.Add(item);
            RecalculateTotal();
        }

        [RelayCommand]
        public void AddService()
        {
            if (SelectedServiceToAdd == null) return;

            var item = new WorkOrderService
            {
                ServiceId = SelectedServiceToAdd.Id,
                Service = SelectedServiceToAdd,
                Price = SelectedServiceToAdd.BasePrice
            };

            AddedServices.Add(item);
            RecalculateTotal();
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

        // NOVO COMANDO: Gerar Orçamento
        [RelayCommand]
        public void GenerateQuote()
        {
            try
            {
                if (SelectedVehicle == null)
                {
                    MessageBox.Show("Selecione um veículo antes de gerar o orçamento.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (AddedParts.Count == 0 && AddedServices.Count == 0)
                {
                    MessageBox.Show("Adicione ao menos uma peça ou serviço para gerar o orçamento.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Criar WorkOrder temporário para o PDF
                var tempOrder = new WorkOrder
                {
                    Id = _editingEntity?.Id ?? 0,
                    VehicleId = SelectedVehicle.Id,
                    Vehicle = SelectedVehicle,
                    DefectReported = DefectReported ?? "",
                    Observations = Observations ?? "",
                    Discount = Discount,
                    Status = WorkOrderStatus.Open
                };

                // Garantir que o Vehicle tem o Client carregado
                if (tempOrder.Vehicle.Client == null)
                    tempOrder.Vehicle.Client = SelectedClient;

                // Copiar peças e serviços
                tempOrder.Parts = AddedParts.Select(p => new WorkOrderPart
                {
                    Part = p.Part,
                    Quantity = p.Quantity,
                    UnitPrice = p.UnitPrice
                }).ToList();

                tempOrder.Services = AddedServices.Select(s => new WorkOrderService
                {
                    Service = s.Service,
                    Price = s.Price
                }).ToList();

                tempOrder.CalculateTotal();

                string filename = $"Orcamento_OS_{tempOrder.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                PdfGenerator.GenerateQuote(tempOrder, filename);

                MessageBox.Show("Orçamento gerado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar orçamento:\n{ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        public async Task Save(string status)
        {
            try
            {
                if (SelectedVehicle == null) { MessageBox.Show("Selecione um Veiculo."); return; }
                if (IsFinalized) { MessageBox.Show("OS fechada."); return; }

                bool isFinishing = status == "Finished";

                if (_editingEntity == null)
                {
                    _editingEntity = new WorkOrder();
                    await _unitOfWork.WorkOrders.AddAsync(_editingEntity);
                }

                _editingEntity.VehicleId = SelectedVehicle.Id;
                _editingEntity.DefectReported = DefectReported ?? "";
                _editingEntity.Observations = Observations ?? "";
                _editingEntity.Discount = Discount;
                _editingEntity.Status = isFinishing ? WorkOrderStatus.Finished : WorkOrderStatus.InProgress;

                // Limpeza antes de salvar
                var oldParts = await _unitOfWork.WorkOrderParts.FindAsync(x => x.WorkOrderId == _editingEntity.Id);
                foreach (var op in oldParts) _unitOfWork.WorkOrderParts.Remove(op);

                var oldServices = await _unitOfWork.WorkOrderServices.FindAsync(x => x.WorkOrderId == _editingEntity.Id);
                foreach (var os in oldServices) _unitOfWork.WorkOrderServices.Remove(os);

                await _unitOfWork.CompleteAsync();

                // Salvar novos itens
                foreach (var p in AddedParts)
                {
                    p.Id = 0;
                    p.WorkOrderId = _editingEntity.Id;
                    p.Part = null;
                    await _unitOfWork.WorkOrderParts.AddAsync(p);

                    if (isFinishing)
                    {
                        var partDb = await _unitOfWork.Parts.GetByIdAsync(p.PartId);
                        partDb?.DebitStock(p.Quantity);
                        if (partDb != null) _unitOfWork.Parts.Update(partDb);
                    }
                }

                foreach (var s in AddedServices)
                {
                    s.Id = 0;
                    s.WorkOrderId = _editingEntity.Id;
                    s.Service = null;
                    await _unitOfWork.WorkOrderServices.AddAsync(s);
                }

                _editingEntity.Parts = AddedParts.ToList();
                _editingEntity.Services = AddedServices.ToList();
                _editingEntity.CalculateTotal();
                _unitOfWork.WorkOrders.Update(_editingEntity);

                await _unitOfWork.CompleteAsync();

                MessageBox.Show(isFinishing ? "OS Finalizada com sucesso!" : "OS Salva com sucesso!");

                // GERAÇÃO DE RECIBO (somente quando finalizar)
                if (isFinishing)
                {
                    try
                    {
                        _editingEntity.Vehicle = SelectedVehicle;
                        if (_editingEntity.Vehicle.Client == null) _editingEntity.Vehicle.Client = SelectedClient;

                        foreach (var item in AddedParts)
                        {
                            var partFound = AvailableParts?.FirstOrDefault(x => x.Id == item.PartId);
                            if (partFound != null) item.Part = partFound;
                        }

                        foreach (var item in AddedServices)
                        {
                            var serviceFound = AvailableServices?.FirstOrDefault(x => x.Id == item.ServiceId);
                            if (serviceFound != null) item.Service = serviceFound;
                        }

                        string filename = $"Recibo_OS_{_editingEntity.Id}.pdf";
                        PdfGenerator.GenerateReceipt(_editingEntity, filename);
                    }
                    catch (Exception pdfEx)
                    {
                        MessageBox.Show("OS Finalizada, mas erro no PDF: " + pdfEx.Message);
                    }
                }

                _navigationService.NavigateTo<WorkOrderListViewModel>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nao foi possivel salvar:\n{ex.Message}", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        [RelayCommand]
        public void Cancel() => _navigationService.NavigateTo<WorkOrderListViewModel>();
    }
}