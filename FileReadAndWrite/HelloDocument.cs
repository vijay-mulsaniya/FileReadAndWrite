using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace FileReadAndWrite
{
    public class HelloDocument : IDocument
    {
        public DocumentMetadata GetMetadata() => new DocumentMetadata { Title = "Hello PDF" };

        public DocumentSettings GetSettings() => new DocumentSettings();

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.Grey.Lighten3);
                page.DefaultTextStyle(x => x.FontSize(16));

                page.Content().Column(col =>
                {
                    col.Item().Text("Hello from QuestPDF!")
                              .FontSize(24)
                              .Bold()
                              .FontColor(Colors.Blue.Medium);

                    col.Item().Text("This is a sample PDF created using QuestPDF in .NET Core.");

                    col.Item().PaddingVertical(10);

                    col.Item().Border(1)
                              .BorderColor(Colors.Grey.Darken2)
                              .Padding(10)
                              .Text("QuestPDF is an intuitive and modern library for PDF generation.");

                    col.Item().PaddingVertical(10);

                    col.Item().Text("Today's Date: " + DateTime.Now.ToShortDateString());
                });
            });
        }
    }
}
