using MiniProject.Modules;

Console.WriteLine("=== Integrated C# Mini Project ===");
var auth = new LoginService();
if (!auth.Login("admin", "Admin@123"))
{
    Console.WriteLine("Login failed.");
    return;
}

Console.WriteLine("Login successful.");
var processor = new DataProcessor();
var values = processor.Process(new[] { 12, 18, 25, 30 });
var reporter = new ReportService();
Console.WriteLine(reporter.CreateSummary(values));
