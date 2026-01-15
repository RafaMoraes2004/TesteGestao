using AutoWorkshopPro.Application.DTOs;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;

namespace AutoWorkshopPro.UI.Services
{
    public static class ExcelExporter
    {
        static ExcelExporter()
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        }

        public static void ExportFinancialReport(
            IEnumerable<ReportDataDTO> data,
            FinancialSummaryDTO summary,
            string filePath)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Relatório Financeiro");

            // Cabeçalho
            worksheet.Cells["A1"].Value = "RELATÓRIO FINANCEIRO - AUTO WORKSHOP PRO";
            worksheet.Cells["A1:D1"].Merge = true;
            worksheet.Cells["A1"].Style.Font.Size = 16;
            worksheet.Cells["A1"].Style.Font.Bold = true;
            worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // Data de geração
            worksheet.Cells["A2"].Value = $"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}";
            worksheet.Cells["A2:D2"].Merge = true;

            // Resumo Financeiro
            int row = 4;
            worksheet.Cells[$"A{row}"].Value = "RESUMO FINANCEIRO";
            worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"A{row}"].Style.Font.Size = 14;

            row++;
            worksheet.Cells[$"A{row}"].Value = "Faturamento Total:";
            worksheet.Cells[$"B{row}"].Value = summary.TotalRevenue;
            worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "R$ #,##0.00";

            row++;
            worksheet.Cells[$"A{row}"].Value = "Custos Totais:";
            worksheet.Cells[$"B{row}"].Value = summary.TotalCosts;
            worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "R$ #,##0.00";

            row++;
            worksheet.Cells[$"A{row}"].Value = "Lucro:";
            worksheet.Cells[$"B{row}"].Value = summary.Profit;
            worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "R$ #,##0.00";
            worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

            row++;
            worksheet.Cells[$"A{row}"].Value = "OS Finalizadas:";
            worksheet.Cells[$"B{row}"].Value = summary.CompletedOrders;

            // Tabela de Dados
            row += 2;
            worksheet.Cells[$"A{row}"].Value = "Descrição";
            worksheet.Cells[$"B{row}"].Value = "Quantidade";
            worksheet.Cells[$"C{row}"].Value = "Valor";
            worksheet.Cells[$"D{row}"].Value = "Data";

            var headerRange = worksheet.Cells[$"A{row}:D{row}"];
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
            headerRange.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(103, 58, 183)); // Purple
            headerRange.Style.Font.Color.SetColor(Color.White);

            row++;
            foreach (var item in data)
            {
                worksheet.Cells[$"A{row}"].Value = item.Description;
                worksheet.Cells[$"B{row}"].Value = item.Quantity;
                worksheet.Cells[$"C{row}"].Value = item.Value;
                worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "R$ #,##0.00";
                worksheet.Cells[$"D{row}"].Value = item.Date.ToString("dd/MM/yyyy");
                row++;
            }

            // Autofit
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Salvar
            var file = new FileInfo(filePath);
            package.SaveAs(file);
        }
    }
}