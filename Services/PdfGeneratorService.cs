using IANESTIMATOR.Models;
using IANESTIMATOR.Utilities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace IANESTIMATOR.Services
{
    public class PdfGeneratorService
    {
        public PdfGeneratorService()
        {
            // Set license for QuestPDF (Community license for open source)
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public void GenerateQuotePdf(Estimate estimate, string filePath)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, estimate));
                    page.Content().Element(c => ComposeContent(c, estimate));
                    page.Footer().Element(ComposeFooter);
                });
            });

            document.GeneratePdf(filePath);
        }

        private void ComposeHeader(IContainer container, Estimate estimate)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("CABINET ESTIMATE").Bold().FontSize(20);
                    column.Item().Text($"Estimate #: {estimate.GetEstimateNumber()}").FontSize(11);
                    column.Item().Text($"Date: {FormatHelper.FormatDate(estimate.CreatedDate)}");
                    if (estimate.ExpirationDate.HasValue)
                    {
                        column.Item().Text($"Valid Until: {FormatHelper.FormatDate(estimate.ExpirationDate.Value)}");
                    }
                });

                row.RelativeItem().AlignRight().Column(column =>
                {
                    column.Item().Text("Custom Cabinets").Bold().FontSize(14);
                    column.Item().Text("123 Workshop Lane");
                    column.Item().Text("(555) 123-4567");
                    column.Item().Text("quotes@customcabinets.com");
                });
            });

            container.PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Medium);
        }

        private void ComposeContent(IContainer container, Estimate estimate)
        {
            container.PaddingTop(15).Column(column =>
            {
                // Customer Info
                column.Item().Element(c => ComposeCustomerInfo(c, estimate));

                // Project Name
                if (!string.IsNullOrEmpty(estimate.ProjectName))
                {
                    column.Item().PaddingTop(10).Text($"Project: {estimate.ProjectName}").Bold().FontSize(12);
                }

                // Cabinet Summary
                column.Item().PaddingTop(15).Element(c => ComposeCabinetSummary(c, estimate));

                // Materials Breakdown
                column.Item().PaddingTop(15).Element(c => ComposeMaterialsBreakdown(c, estimate));

                // Hardware Breakdown
                column.Item().PaddingTop(15).Element(c => ComposeHardwareBreakdown(c, estimate));

                // Cost Summary
                column.Item().PaddingTop(15).Element(c => ComposeCostSummary(c, estimate));

                // Timeline
                column.Item().PaddingTop(15).Text($"Estimated Timeline: {FormatHelper.ToWorkingDays(estimate.EstimatedWorkingDays)}").Bold();

                // Terms
                column.Item().PaddingTop(15).Element(ComposeTerms);

                // Notes
                if (!string.IsNullOrEmpty(estimate.Notes))
                {
                    column.Item().PaddingTop(15).Column(c =>
                    {
                        c.Item().Text("Notes:").Bold();
                        c.Item().Text(estimate.Notes);
                    });
                }

                // Signature Line
                column.Item().PaddingTop(30).Element(ComposeSignature);
            });
        }

        private void ComposeCustomerInfo(IContainer container, Estimate estimate)
        {
            container.Background(Colors.Grey.Lighten4).Padding(10).Column(column =>
            {
                column.Item().Text("PREPARED FOR:").Bold();
                if (!string.IsNullOrEmpty(estimate.CustomerName))
                    column.Item().Text(estimate.CustomerName);
                if (!string.IsNullOrEmpty(estimate.CustomerAddress))
                    column.Item().Text(estimate.CustomerAddress);

                var cityStateZip = string.Join(", ",
                    new[] { estimate.CustomerCity, estimate.CustomerState }.Where(s => !string.IsNullOrEmpty(s)));
                if (!string.IsNullOrEmpty(estimate.CustomerZip))
                    cityStateZip += " " + estimate.CustomerZip;
                if (!string.IsNullOrEmpty(cityStateZip))
                    column.Item().Text(cityStateZip.Trim());

                var contactLine = string.Join(" | ",
                    new[] { estimate.CustomerPhone, estimate.CustomerEmail }.Where(s => !string.IsNullOrEmpty(s)));
                if (!string.IsNullOrEmpty(contactLine))
                    column.Item().Text(contactLine);
            });
        }

        private void ComposeCabinetSummary(IContainer container, Estimate estimate)
        {
            container.Column(column =>
            {
                column.Item().Text("CABINET SUMMARY").Bold().FontSize(11);
                column.Item().PaddingTop(5).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Cabinet").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Dimensions").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Doors").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Drawers").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Qty").Bold();
                    });

                    foreach (var cabinet in estimate.Cabinets)
                    {
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text($"{cabinet.Name} ({FormatHelper.GetCabinetTypeName(cabinet.CabinetType)})");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text(cabinet.GetDimensionString());
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text(cabinet.NumberOfDoors.ToString());
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text(cabinet.NumberOfDrawers.ToString());
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                            .Text(cabinet.Quantity.ToString());
                    }
                });

                column.Item().PaddingTop(5).Text(
                    $"Totals: {estimate.TotalCabinetCount} cabinets, {estimate.TotalDoorCount} doors, {estimate.TotalDrawerCount} drawers")
                    .Italic();
            });
        }

        private void ComposeMaterialsBreakdown(IContainer container, Estimate estimate)
        {
            var materialItems = estimate.GetLineItemsByCategory(ItemCategory.Materials).ToList();
            if (!materialItems.Any()) return;

            container.Column(column =>
            {
                column.Item().Text("MATERIALS").Bold().FontSize(11);
                column.Item().PaddingTop(5).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(4);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Description").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Qty").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Unit Price").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Extended").Bold();
                    });

                    foreach (var item in materialItems)
                    {
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Description);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                            .Text($"{item.Quantity:0.##} {item.Unit}");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                            .Text(FormatHelper.ToCurrency(item.UnitPrice));
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                            .Text(FormatHelper.ToCurrency(item.ExtendedPrice));
                    }

                    table.Cell().ColumnSpan(3).Padding(5).AlignRight().Text("Materials Subtotal:").Bold();
                    table.Cell().Padding(5).AlignRight().Text(FormatHelper.ToCurrency(estimate.MaterialsCost)).Bold();
                });
            });
        }

        private void ComposeHardwareBreakdown(IContainer container, Estimate estimate)
        {
            var hardwareItems = estimate.GetLineItemsByCategory(ItemCategory.Hardware).ToList();
            if (!hardwareItems.Any()) return;

            container.Column(column =>
            {
                column.Item().Text("HARDWARE").Bold().FontSize(11);
                column.Item().PaddingTop(5).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(4);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Description").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Qty").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Unit Price").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Extended").Bold();
                    });

                    foreach (var item in hardwareItems)
                    {
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Description);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                            .Text($"{item.Quantity:0} {item.Unit}");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                            .Text(FormatHelper.ToCurrency(item.UnitPrice));
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                            .Text(FormatHelper.ToCurrency(item.ExtendedPrice));
                    }

                    table.Cell().ColumnSpan(3).Padding(5).AlignRight().Text("Hardware Subtotal:").Bold();
                    table.Cell().Padding(5).AlignRight().Text(FormatHelper.ToCurrency(estimate.HardwareCost)).Bold();
                });
            });
        }

        private void ComposeCostSummary(IContainer container, Estimate estimate)
        {
            container.Row(row =>
            {
                row.RelativeItem(); // Spacer

                row.ConstantItem(250).Background(Colors.Grey.Lighten4).Padding(10).Column(column =>
                {
                    column.Item().Text("COST SUMMARY").Bold().FontSize(11);
                    column.Item().PaddingTop(10).Row(r =>
                    {
                        r.RelativeItem().Text("Materials:");
                        r.ConstantItem(100).AlignRight().Text(FormatHelper.ToCurrency(estimate.MaterialsCost));
                    });
                    column.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Hardware:");
                        r.ConstantItem(100).AlignRight().Text(FormatHelper.ToCurrency(estimate.HardwareCost));
                    });
                    if (estimate.FinishCost > 0)
                    {
                        column.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Finishing:");
                            r.ConstantItem(100).AlignRight().Text(FormatHelper.ToCurrency(estimate.FinishCost));
                        });
                    }
                    column.Item().Row(r =>
                    {
                        r.RelativeItem().Text($"Labor ({estimate.EstimatedLaborHours:0.#} hrs @ {FormatHelper.ToCurrency(estimate.LaborRatePerHour)}/hr):");
                        r.ConstantItem(100).AlignRight().Text(FormatHelper.ToCurrency(estimate.LaborCost));
                    });

                    column.Item().PaddingTop(5).LineHorizontal(1);

                    column.Item().PaddingTop(5).Row(r =>
                    {
                        r.RelativeItem().Text("Subtotal:").Bold();
                        r.ConstantItem(100).AlignRight().Text(FormatHelper.ToCurrency(estimate.SubTotal)).Bold();
                    });
                    column.Item().Row(r =>
                    {
                        r.RelativeItem().Text($"Tax ({estimate.TaxRate * 100:0.##}%):");
                        r.ConstantItem(100).AlignRight().Text(FormatHelper.ToCurrency(estimate.TaxAmount));
                    });

                    column.Item().PaddingTop(5).LineHorizontal(2);

                    column.Item().PaddingTop(5).Row(r =>
                    {
                        r.RelativeItem().Text("GRAND TOTAL:").Bold().FontSize(12);
                        r.ConstantItem(100).AlignRight().Text(FormatHelper.ToCurrency(estimate.GrandTotal)).Bold().FontSize(12);
                    });
                });
            });
        }

        private void ComposeTerms(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TERMS & CONDITIONS").Bold().FontSize(9);
                column.Item().Text("- 50% deposit required to begin work").FontSize(8);
                column.Item().Text("- Balance due upon completion").FontSize(8);
                column.Item().Text("- Quote valid for 30 days from date of issue").FontSize(8);
                column.Item().Text("- Prices subject to change for custom materials or special orders").FontSize(8);
            });
        }

        private void ComposeSignature(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("Customer Signature: ________________________________");
                    column.Item().PaddingTop(20).Text("Date: ________________");
                });

                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("Authorized By: ________________________________");
                    column.Item().PaddingTop(20).Text("Date: ________________");
                });
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.AlignCenter().Text(text =>
            {
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
        }
    }
}
