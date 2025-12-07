using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FileReadAndWrite.QuestPdfExamples
{
    public class InvoiceGenerator
    {
        public static void GenerateInvoice(InvoiceModel model)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            // Instead of using QuestPDF.Html, use Fluent API to create the document
            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);

                    page.Content().Column(column =>
                    {
                        column.Item().Text($"Invoice No: {model.InvoiceNo}");
                        column.Item().Text($"Invoice Date: {model.InvoiceDate:dd MMM yyyy}");
                        column.Item().Text($"Customer Name: {model.CustomerName}");
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(100); // Item Name
                                columns.ConstantColumn(50);  // Qty
                                columns.ConstantColumn(50);  // Rate
                                columns.ConstantColumn(50);  // Total
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Item Name");
                                header.Cell().Text("Qty");
                                header.Cell().Text("Rate");
                                header.Cell().Text("Total");
                            });

                            foreach (var item in model.Items)
                            {
                                table.Cell().Text(item.ItemName);
                                table.Cell().Text(item.Qty.ToString());
                                table.Cell().Text($"₹{item.Rate}");
                                table.Cell().Text($"₹{item.Total}");
                            }
                        });

                        column.Item().Text($"Grand Total: ₹{model.GrandTotal}");
                    });
                });
            });

            document.GeneratePdf("InvoiceOutput.pdf");
        }
    }
}
