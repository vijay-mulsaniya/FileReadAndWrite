using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using CsvHelper;
using CsvHelper.Configuration.Attributes;
using HtmlAgilityPack;
using OfficeOpenXml;

namespace FileReadAndWrite
{
    public class FolderManage
    {
        public static void CreateRenameDeleteFolder()
        {
            string basePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "DemoFolder");

            // 1. Create
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
                Console.WriteLine($"Created: {basePath}");
            }

            // 2. Rename (move)
            string? baseDirectory = Path.GetDirectoryName(basePath);
            if (baseDirectory != null)
            {
                string renamedPath = Path.Combine(baseDirectory, "DemoFolder_Renamed");
                if (Directory.Exists(basePath))
                {
                    Directory.Move(basePath, renamedPath);
                    Console.WriteLine($"Renamed to: {renamedPath}");
                }

                // 3. Delete (recursive)
                if (Directory.Exists(renamedPath))
                {
                    Directory.Delete(renamedPath, recursive: true);
                    Console.WriteLine($"Deleted: {renamedPath}");
                }
            }
            else
            {
                Console.WriteLine("Failed to retrieve the base directory.");
            }
        }
    }
    public class ListFilesDemo
    {
        public static void GetFiles()
        {
            string path = @"D:\002_Computer_Class\Students\Vedant\CsharpLesson1\CSharpBasicLearning\bin\Debug\net9.0"; // change as needed
            if (!Directory.Exists(path))
            {
                Console.WriteLine("Folder not found");
                return;
            }

            // Get all files
            var allFiles = Directory.GetFiles(path);
            Console.WriteLine("All files:");
            foreach (var f in allFiles) Console.WriteLine(f);

            // Get files with pattern and search subfolders
            var csvFiles = Directory.EnumerateFiles(path, "*.csv", SearchOption.AllDirectories);
            Console.WriteLine("\nCSV files (recursive):");
            foreach (var f in csvFiles) Console.WriteLine(f);

            // Example: get just file names
            var names = allFiles.Select(Path.GetFileName);
            Console.WriteLine("\nFile names only:");
            foreach (var n in names) Console.WriteLine(n);
        }
    }
    public class CopyFilesDemo
    {
        public static void CopyFiles()
        {
            string source = @"C:\SourceFolder";
            string dest = @"C:\DestFolder";
            Directory.CreateDirectory(dest);

            foreach (var srcPath in Directory.EnumerateFiles(source))
            {
                string fileName = Path.GetFileName(srcPath);
                string destPath = Path.Combine(dest, fileName);

                // copy and overwrite if exists
                File.Copy(srcPath, destPath, overwrite: true);
                Console.WriteLine($"Copied {fileName} -> {destPath}");
            }
        }
    }
    public class DeleteFilesDemo
    {
        public static void DeleteFiles()
        {
            string folder = @"C:\SomeFolder";
            foreach (var file in Directory.EnumerateFiles(folder, "*.tmp"))
            {
                try
                {
                    File.Delete(file);
                    Console.WriteLine($"Deleted: {file}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to delete {file}: {ex.Message}");
                }
            }
        }
    }
    public class TextFileDemo
    {
        public static void ReadTextFile()
        {
            string file = "notes.txt";
            File.WriteAllText(file, "Hello students!\nLine 2");
            string content = File.ReadAllText(file);
            Console.WriteLine(content);

            File.AppendAllText(file, "\nAppended line.");
            var lines = File.ReadAllLines(file);
            Console.WriteLine($"Total lines: {lines.Length}");
        }
    }
    public class CsvDemo
    {
        public class Student
        {
            //CsvHelper package Insatall, Index is comming from CSV Helper.
            [Index(0)] public int Id { get; set; }
            [Index(1)] public string Name { get; set; } = "";
        }

        public static void WriteAndReadCsvFile()
        {
            var records = new List<Student> {
                new Student { Id = 1, Name = "Amit" },
                new Student { Id = 2, Name = "Seema" }
            };

            // Write
            using (var writer = new StreamWriter("students.csv"))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(records);
            }

            // Read
            using (var reader = new StreamReader("students.csv"))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var read = csv.GetRecords<Student>();
                foreach (var r in read) Console.WriteLine($"{r.Id} - {r.Name}");
            }
        }
    }
    public class ExcelDemo
    {
        //Installed Nugate package 8.3.1
        public static void ReadWriteExcelFile()
        {
            ExcelPackage.License.SetNonCommercialPersonal("NonCommercial"); // this is important...

            var file = "students.xlsx";

            // Create
            using (var p = new ExcelPackage())
            {
                var ws = p.Workbook.Worksheets.Add("Sheet1");
                ws.Cells[1, 1].Value = "Id";
                ws.Cells[1, 2].Value = "Name";

                ws.Cells[2, 1].Value = 1;
                ws.Cells[2, 2].Value = "Vijay";

                p.SaveAs(new FileInfo(file));
                Console.WriteLine("Excel created");
            }

            // Read
            using (var p = new ExcelPackage(new FileInfo(file)))
            {
                var ws = p.Workbook.Worksheets["Sheet1"];
                var id = ws.Cells[2, 1].GetValue<int>();
                var name = ws.Cells[2, 2].GetValue<string>();
                Console.WriteLine($"{id} - {name}");
            }
        }
    }
    public class JsonDemo
    {
        public class Course
        {
            public int Id { get; set; }
            public string Title { get; set; } = "";
        }
        public static void ReadWriteJson()
        {
            var course = new Course { Id = 10, Title = "C# Basics" };
            var options = new JsonSerializerOptions { WriteIndented = true };

            // Write
            File.WriteAllText("course.json", JsonSerializer.Serialize(course, options));
            Console.WriteLine("JSON written");

            // Read
            var json = File.ReadAllText("course.json");
            var read = JsonSerializer.Deserialize<Course>(json);
            Console.WriteLine($"{read!.Id} - {read.Title}");
        }
    }
    public class XmlDemo
    {
        public static void ReadAndWriteXML()
        {
            var doc = new XDocument(
                new XElement("Students",
                    new XElement("Student", new XAttribute("Id", 1),
                        new XElement("Name", "Vijay")),
                    new XElement("Student", new XAttribute("Id", 2),
                        new XElement("Name", "Seema"))
                )
            );

            doc.Save("students.xml");
            Console.WriteLine("XML saved");

            // Read
            var read = XDocument.Load("students.xml");
            foreach (var s in read.Descendants("Student"))
            {
                Console.WriteLine($"Id: {s.Attribute("Id")?.Value}, Name: {s.Element("Name")?.Value}");
            }
        }
    }
    public class HtmlDemo
    {
        static void Main()
        {
            var html = @"<html><body><a href='https://example.com'>Example</a></body></html>";
            File.WriteAllText("sample.html", html);

            var doc = new HtmlDocument(); // Install package HtmlAgilityPack
            doc.Load("sample.html");
            var links = doc.DocumentNode.SelectNodes("//a");
            foreach (var a in links)
            {
                Console.WriteLine($"Text: {a.InnerText}, Href: {a.GetAttributeValue("href", "")}");
            }
        }
    }


}
