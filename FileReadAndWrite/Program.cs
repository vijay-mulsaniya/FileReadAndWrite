using FileReadAndWrite;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;

internal class Program
{
    private static void Main()
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = new HelloDocument();
        document.GeneratePdf("HelloDemo.pdf");

        Console.WriteLine("PDF Created: HelloDemo.pdf");
    }
}