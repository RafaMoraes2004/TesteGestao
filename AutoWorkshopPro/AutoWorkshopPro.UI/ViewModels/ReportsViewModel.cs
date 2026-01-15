using AutoWorkshopPro.Application.DTOs;
using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.Domain.Interfaces;
using AutoWorkshopPro.UI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;

        // CORREÇÃO: Filtro padrão do mês atual
        [ObservableProperty] private DateTime _startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        [ObservableProperty] private DateTime _endDate = DateTime.Now.Date.AddDays(1).AddSeconds(-1); // até o fim de hoje

        [ObservableProperty] private decimal _totalRevenue;
        [ObservableProperty] private decimal _totalCosts;
        [ObservableProperty] private decimal _profit;
        [ObservableProperty] private int _completedOrders;
        [ObservableProperty] private ISeries[] _revenueSeries = Array.Empty<ISeries>();
        [ObservableProperty] private Axis[] _xAxes = Array.Empty<Axis>();
        [ObservableProperty] private ISeries[] _topPartsSeries = Array.Empty<ISeries>();
        [ObservableProperty] private ObservableCollection<ReportDataDTO> _reportData = new();
        [ObservableProperty] private bool _isLoading;
        [ObservableProperty] private string _debugInfo = ""; // Para debug

        public ReportsViewModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _ = LoadReportDataAsync();
        }

        [RelayCommand]
        public async Task LoadReportDataAsync()
        {
            IsLoading = true;

            try
            {
                // CORREÇÃO: Normalizar datas para início/fim do dia
                var startDateNormalized = StartDate.Date;
                var endDateNormalized = EndDate.Date.AddDays(1).AddSeconds(-1);

                Debug.WriteLine($"[RELATÓRIO] Buscando OS de {startDateNormalized:dd/MM/yyyy HH:mm} até {endDateNormalized:dd/MM/yyyy HH:mm}");

                // Buscar TODAS as OS primeiro (para debug)
                var allOrders = await _unitOfWork.WorkOrders.GetAllAsync();
                var allOrdersList = allOrders.ToList();

                Debug.WriteLine($"[RELATÓRIO] Total de OS no banco: {allOrdersList.Count}");
                Debug.WriteLine($"[RELATÓRIO] OS Finalizadas: {allOrdersList.Count(o => o.Status == WorkOrderStatus.Finished)}");

                // Mostrar todas as OS finalizadas (para debug)
                foreach (var o in allOrdersList.Where(x => x.Status == WorkOrderStatus.Finished))
                {
                    Debug.WriteLine($"[RELATÓRIO] OS #{o.Id} - Finalizada em: {o.FinishedDate:dd/MM/yyyy HH:mm} - Valor: R$ {o.TotalAmount:F2}");
                }

                // Filtrar por período
                var orders = allOrdersList
                    .Where(o => o.Status == WorkOrderStatus.Finished
                             && o.FinishedDate.HasValue
                             && o.FinishedDate.Value >= startDateNormalized
                             && o.FinishedDate.Value <= endDateNormalized)
                    .ToList();

                Debug.WriteLine($"[RELATÓRIO] OS no período filtrado: {orders.Count}");

                DebugInfo = $"Total OS: {allOrdersList.Count} | Finalizadas: {allOrdersList.Count(o => o.Status == WorkOrderStatus.Finished)} | No período: {orders.Count}";

                if (orders.Count == 0)
                {
                    MessageBox.Show(
                        $"Nenhuma OS finalizada encontrada no período:\n" +
                        $"De: {startDateNormalized:dd/MM/yyyy}\n" +
                        $"Até: {endDateNormalized:dd/MM/yyyy}\n\n" +
                        $"Total de OS finalizadas no sistema: {allOrdersList.Count(o => o.Status == WorkOrderStatus.Finished)}",
                        "Aviso",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                // Calcular KPIs
                TotalRevenue = orders.Sum(o => o.TotalAmount);

                decimal costs = 0;
                foreach (var order in orders)
                {
                    var parts = await _unitOfWork.WorkOrderParts.FindAsync(p => p.WorkOrderId == order.Id);
                    foreach (var part in parts)
                    {
                        var partData = await _unitOfWork.Parts.GetByIdAsync(part.PartId);
                        if (partData != null) costs += partData.CostPrice * part.Quantity;
                    }
                }

                TotalCosts = costs;
                Profit = TotalRevenue - TotalCosts;
                CompletedOrders = orders.Count;

                // Gráfico de Faturamento Mensal
                var monthlyData = orders
                    .GroupBy(o => new { o.FinishedDate!.Value.Year, o.FinishedDate.Value.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                    .Select(g => new
                    {
                        Month = $"{g.Key.Month:D2}/{g.Key.Year}",
                        Total = g.Sum(o => (double)o.TotalAmount)
                    })
                    .ToList();

                if (monthlyData.Any())
                {
                    RevenueSeries = new ISeries[]
                    {
                        new ColumnSeries<double>
                        {
                            Name = "Faturamento",
                            Values = monthlyData.Select(m => m.Total).ToArray(),
                            Fill = new SolidColorPaint(new SKColor(103, 58, 183)),
                            Stroke = null,
                            DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                            DataLabelsSize = 12,
                            DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                        }
                    };

                    XAxes = new Axis[]
                    {
                        new Axis
                        {
                            Labels = monthlyData.Select(m => m.Month).ToArray(),
                            LabelsRotation = 45
                        }
                    };
                }
                else
                {
                    RevenueSeries = Array.Empty<ISeries>();
                    XAxes = new Axis[] { new Axis { Labels = new[] { "Sem dados" } } };
                }

                // Top 5 Peças Mais Vendidas
                var allParts = await _unitOfWork.WorkOrderParts.GetAllAsync();
                var partsInPeriod = allParts
                    .Where(p => orders.Any(o => o.Id == p.WorkOrderId))
                    .ToList();

                var topParts = partsInPeriod
                    .GroupBy(p => p.PartId)
                    .Select(g => new { PartId = g.Key, Qty = g.Sum(x => x.Quantity) })
                    .OrderByDescending(x => x.Qty)
                    .Take(5)
                    .ToList();

                if (topParts.Any())
                {
                    var partNames = new string[topParts.Count];
                    var partQuantities = new int[topParts.Count];

                    for (int i = 0; i < topParts.Count; i++)
                    {
                        var part = await _unitOfWork.Parts.GetByIdAsync(topParts[i].PartId);
                        partNames[i] = part?.Name ?? "Desconhecido";
                        partQuantities[i] = topParts[i].Qty;
                    }

                    TopPartsSeries = new ISeries[]
                    {
                         new RowSeries<int>
                        {
                            Name = "Quantidade Vendida",
                            Values = partQuantities,
                            Fill = new SolidColorPaint(SKColors.Orange),
                            DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                            DataLabelsSize = 12
                        }
                    };
                }

                // Grid de Dados
                ReportData.Clear();
                foreach (var order in orders)
                {
                    ReportData.Add(new ReportDataDTO
                    {
                        Description = $"OS #{order.Id}",
                        Quantity = 1,
                        Value = order.TotalAmount,
                        Date = order.FinishedDate!.Value
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar relatorio: {ex.Message}\n\n{ex.StackTrace}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                Debug.WriteLine($"[RELATÓRIO ERRO] {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void ExportToExcel()
        {
            try
            {
                var summary = new FinancialSummaryDTO
                {
                    TotalRevenue = TotalRevenue,
                    TotalCosts = TotalCosts,
                    Profit = Profit,
                    CompletedOrders = CompletedOrders
                };

                string filename = $"Relatorio_Financeiro_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                ExcelExporter.ExportFinancialReport(ReportData, summary, filename);
                MessageBox.Show($"Relatorio exportado!\n{filename}", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                Process.Start(new ProcessStartInfo(filename) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao exportar: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}