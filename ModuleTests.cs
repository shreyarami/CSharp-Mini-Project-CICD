using MiniProject.Modules;
using Xunit;

namespace MiniProject.Tests;

public class ModuleTests
{
    [Fact]
    public void LoginService_AcceptsDemoCredentials()
    {
        Assert.True(new LoginService().Login("admin", "Admin@123"));
    }

    [Fact]
    public void LoginService_RejectsIncorrectCredentials()
    {
        Assert.False(new LoginService().Login("admin", "wrong"));
    }

    [Fact]
    public void DataProcessor_RemovesNegativeValuesAndSorts()
    {
        var result = new DataProcessor().Process(new[] { 5, -2, 3, 1 });
        Assert.Equal(new[] { 1, 3, 5 }, result);
    }

    [Fact]
    public void ReportService_CreatesExpectedSummary()
    {
        var report = new ReportService().CreateSummary(new[] { 10, 20, 30 });
        Assert.Equal("Report: Count = 3, Total = 60, Average = 20.00.", report);
    }
}
