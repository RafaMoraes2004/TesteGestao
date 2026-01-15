using AutoWorkshopPro.Domain.Enums;
using AutoWorkshopPro.Domain.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;

namespace AutoWorkshopPro.UI.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IUnitOfWork _unitOfWork;

        // KPIs
        [ObservableProperty] private int _totalClients;
        [ObservableProperty] private int _totalVehicles;
        [ObservableProperty] private int _activeOS;
        [ObservableProperty] private decimal _monthlyRevenue;

        // Gráficos
        [ObservableProperty]
        private ISeries[] _revenueSeries = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = new double[] { 0, 0, 0, 0, 0, 0 },
                Fill = null,
                GeometrySize = 10,
                Name = "Faturamento",
                Stroke = new SolidColorPaint(SKColors.Purple) { StrokeThickness = 3 }
            }
        };

        [ObservableProperty]
        private Axis[] _xAxes = new Axis[]
        {
            new Axis
            {
                Labels = new string[] { "Carregando..." }
            }
        };

        public DashboardViewModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _ = LoadDashboardDataAsync();
        }

        private async Task LoadDashboardDataAsync()
        {
            try
            {
                // === DADOS REAIS ===

                // 1. Clientes
                var clients = await _unitOfWork.Clients.GetAllAsync();
                TotalClients = clients.Count();

                // 2. Veículos
                var vehicles = await _unitOfWork.Vehicles.GetAllAsync();
                TotalVehicles = vehicles.Count();

                // 3. OS Ativas (não finalizadas e não canceladas)
                var orders = await _unitOfWork.WorkOrders.GetAllAsync();
                var ordersList = orders.ToList();

                ActiveOS = ordersList.Count(o =>
                    o.Status != WorkOrderStatus.Finished &&
                    o.Status != WorkOrderStatus.Canceled);

                // 4. Faturamento do Mês Atual
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                MonthlyRevenue = ordersList
                    .Where(o => o.Status == WorkOrderStatus.Finished
                             && o.FinishedDate.HasValue
                             && o.FinishedDate.Value.Month == currentMonth
                             && o.FinishedDate.Value.Year == currentYear)
                    .Sum(o => o.TotalAmount);

                // === GRÁFICO COM DADOS REAIS DOS ÚLTIMOS 6 MESES ===

                var sixMonthsAgo = DateTime.Now.AddMonths(-5).Date; // últimos 6 meses incluindo o atual

                var monthlyData = ordersList
                    .Where(o => o.Status == WorkOrderStatus.Finished
                             && o.FinishedDate.HasValue
                             && o.FinishedDate.Value >= sixMonthsAgo)
                    .GroupBy(o => new {
                        Year = o.FinishedDate!.Value.Year,
                        Month = o.FinishedDate.Value.Month
                    })
                    .Select(g => new
                    {
                        Date = new DateTime(g.Key.Year, g.Key.Month, 1),
                        Total = g.Sum(o => (double)o.TotalAmount)
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                // Se não houver dados, criar estrutura vazia dos últimos 6 meses
                var allMonths = new List<(DateTime Date, double Total)>();

                for (int i = 5; i >= 0; i--)
                {
                    var month = DateTime.Now.AddMonths(-i);
                    var firstDay = new DateTime(month.Year, month.Month, 1);

                    var existing = monthlyData.FirstOrDefault(x =>
                        x.Date.Year == firstDay.Year &&
                        x.Date.Month == firstDay.Month);

                    allMonths.Add((firstDay, existing?.Total ?? 0));
                }

                // Atualizar gráfico
                RevenueSeries = new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Values = allMonths.Select(m => m.Total).ToArray(),
                        Fill = null,
                        GeometrySize = 12,
                        Name = "Faturamento (R$)",
                        Stroke = new SolidColorPaint(new SKColor(103, 58, 183)) { StrokeThickness = 4 },
                        GeometryFill = new SolidColorPaint(new SKColor(103, 58, 183)),
                        GeometryStroke = new SolidColorPaint(SKColors.White) { StrokeThickness = 3 },
                        LineSmoothness = 0.5
                    }
                };

                XAxes = new Axis[]
                {
                    new Axis
                    {
                        Labels = allMonths.Select(m => m.Date.ToString("MMM/yy")).ToArray(),
                        LabelsRotation = 0,
                        SeparatorsPaint = new SolidColorPaint(new SKColor(200, 200, 200)) { StrokeThickness = 1 }
                    }
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar dashboard: {ex.Message}");
            }
        }
    }
}