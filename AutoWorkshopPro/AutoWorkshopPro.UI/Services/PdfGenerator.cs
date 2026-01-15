using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AutoWorkshopPro.Domain.Entities;
using System.Diagnostics;
using System.Linq;

namespace AutoWorkshopPro.UI.Services
{
    public static class PdfGenerator
    {
        // RECIBO ORIGINAL (mantido)
        public static void GenerateReceipt(WorkOrder os, string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("OFICINA AUTO PRO").FontSize(20).Bold().FontColor(Colors.Blue.Medium);
                            col.Item().Text($"RECIBO - OS #{os.Id}").FontSize(14).Bold();
                            col.Item().Text($"Emitido em: {os.FinishedDate:dd/MM/yyyy HH:mm}");
                        });

                        row.ConstantItem(100).AlignRight().Text("FINALIZADO").FontSize(12).Bold().FontColor(Colors.Green.Medium);
                    });

                    page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                    {
                        col.Item().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Column(c =>
                        {
                            string cliente = os.Vehicle?.Client?.Name ?? "Cliente Nao Identificado";
                            string veiculo = os.Vehicle != null ? $"{os.Vehicle.Brand} {os.Vehicle.Model} - {os.Vehicle.Plate}" : "Veiculo Nao Identificado";

                            c.Item().Text($"CLIENTE: {cliente}").Bold();
                            c.Item().Text($"VEICULO: {veiculo}");
                        });

                        col.Item().PaddingVertical(10);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Descricao").Bold();
                                header.Cell().Element(CellStyle).Text("Qtd").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Total").Bold();

                                static IContainer CellStyle(IContainer container) => container.BorderBottom(1).BorderColor(Colors.Grey.Darken1).Padding(5);
                            });

                            if (os.Parts != null)
                            {
                                foreach (var part in os.Parts)
                                {
                                    table.Cell().Element(CellStyle).Text(part.Part?.Name ?? "Peca");
                                    table.Cell().Element(CellStyle).Text(part.Quantity.ToString());
                                    table.Cell().Element(CellStyle).AlignRight().Text($"R$ {part.TotalValue:F2}");
                                }
                            }

                            if (os.Services != null)
                            {
                                foreach (var serv in os.Services)
                                {
                                    table.Cell().Element(CellStyle).Text(serv.Service?.Description ?? "Servico");
                                    table.Cell().Element(CellStyle).Text("1");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"R$ {serv.Price:F2}");
                                }
                            }

                            static IContainer CellStyle(IContainer container) => container.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5);
                        });

                        col.Item().PaddingVertical(10);

                        col.Item().AlignRight().Column(c =>
                        {
                            c.Item().Text($"Desconto: R$ {os.Discount:F2}");
                            c.Item().Text($"TOTAL PAGO: R$ {os.TotalAmount:F2}").FontSize(16).Bold();
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Documento fiscal - Pagina ");
                        x.CurrentPageNumber();
                    });
                });
            })
            .GeneratePdf(filePath);

            try
            {
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch { }
        }

        // NOVO: ORÇAMENTO (SEM VALOR FISCAL)
        public static void GenerateQuote(WorkOrder os, string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("OFICINA AUTO PRO").FontSize(20).Bold().FontColor(Colors.Purple.Medium);
                            col.Item().Text($"ORÇAMENTO - OS #{os.Id}").FontSize(16).Bold().FontColor(Colors.Orange.Medium);
                            col.Item().Text($"Gerado em: {System.DateTime.Now:dd/MM/yyyy HH:mm}");
                        });

                        row.ConstantItem(120).AlignRight().Column(c =>
                        {
                            c.Item().Text("SEM VALOR FISCAL").FontSize(10).Bold().FontColor(Colors.Red.Medium);
                            c.Item().Text($"Validade: 7 dias").FontSize(9).Italic();
                        });
                    });

                    page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                    {
                        col.Item().Background(Colors.Grey.Lighten3).Padding(10).Column(c =>
                        {
                            string cliente = os.Vehicle?.Client?.Name ?? "Cliente Nao Identificado";
                            string veiculo = os.Vehicle != null ? $"{os.Vehicle.Brand} {os.Vehicle.Model} - {os.Vehicle.Plate}" : "Veiculo Nao Identificado";
                            string defeito = string.IsNullOrWhiteSpace(os.DefectReported) ? "Nao informado" : os.DefectReported;

                            c.Item().Text($"CLIENTE: {cliente}").Bold();
                            c.Item().Text($"VEICULO: {veiculo}");
                            c.Item().Text($"DEFEITO RELATADO: {defeito}").FontSize(10).Italic();
                        });

                        col.Item().PaddingVertical(15);

                        col.Item().Text("SERVIÇOS E PEÇAS ORÇADOS").FontSize(14).Bold();
                        col.Item().PaddingVertical(5);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Descricao").Bold();
                                header.Cell().Element(CellStyle).Text("Qtd").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Unitario").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Total").Bold();

                                static IContainer CellStyle(IContainer container) => container.Background(Colors.Purple.Lighten3).BorderBottom(1).BorderColor(Colors.Purple.Medium).Padding(5);
                            });

                            if (os.Parts != null)
                            {
                                foreach (var part in os.Parts)
                                {
                                    table.Cell().Element(CellStyle).Text(part.Part?.Name ?? "Peca");
                                    table.Cell().Element(CellStyle).Text(part.Quantity.ToString());
                                    table.Cell().Element(CellStyle).AlignRight().Text($"R$ {part.UnitPrice:F2}");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"R$ {part.TotalValue:F2}");
                                }
                            }

                            if (os.Services != null)
                            {
                                foreach (var serv in os.Services)
                                {
                                    table.Cell().Element(CellStyle).Text(serv.Service?.Description ?? "Servico");
                                    table.Cell().Element(CellStyle).Text("1");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"R$ {serv.Price:F2}");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"R$ {serv.Price:F2}");
                                }
                            }

                            static IContainer CellStyle(IContainer container) => container.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5);
                        });

                        col.Item().PaddingVertical(15);

                        col.Item().AlignRight().Column(c =>
                        {
                            if (os.Discount > 0)
                                c.Item().Text($"Desconto: R$ {os.Discount:F2}").FontSize(12);

                            c.Item().Background(Colors.Purple.Lighten4).Padding(10).Text($"VALOR ESTIMADO: R$ {os.TotalAmount:F2}").FontSize(18).Bold();
                        });

                        col.Item().PaddingVertical(20);

                        col.Item().Background(Colors.Yellow.Lighten4).Padding(10).Column(c =>
                        {
                            c.Item().Text("OBSERVAÇÕES IMPORTANTES:").FontSize(11).Bold();
                            c.Item().Text("• Este é um ORÇAMENTO, não possui valor fiscal.").FontSize(9);
                            c.Item().Text("• Os valores podem variar caso sejam encontrados problemas adicionais.").FontSize(9);
                            c.Item().Text("• O orçamento tem validade de 7 dias.").FontSize(9);
                            c.Item().Text("• Após aprovação, a ordem de serviço será iniciada.").FontSize(9);
                        });
                    });

                    page.Footer().AlignCenter().Column(c =>
                    {
                        c.Item().Text("Este documento NÃO possui valor fiscal - Apenas para aprovação do cliente").FontSize(9).Italic();
                        c.Item().Text(x =>
                        {
                            x.Span("Pagina ");
                            x.CurrentPageNumber();
                        });
                    });
                });
            })
            .GeneratePdf(filePath);

            try
            {
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch { }
        }
    }
}