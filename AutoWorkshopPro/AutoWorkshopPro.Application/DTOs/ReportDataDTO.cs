using AutoWorkshopPro.Application.Interfaces;
using AutoWorkshopPro.Application.Services;
using AutoWorkshopPro.Domain.Entities;
using System;

namespace AutoWorkshopPro.Application.DTOs
{
    public class ReportDataDTO
    {
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Value { get; set; }
        public DateTime Date { get; set; }
    }

    public class FinancialSummaryDTO
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalCosts { get; set; }
        public decimal Profit { get; set; }
        public int CompletedOrders { get; set; }
    }
}
