namespace MiniProject.Modules;

/// <summary>Creates a readable summary from processed data.</summary>
public class ReportService
{
    public string CreateSummary(IReadOnlyCollection<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (values.Count == 0)
            return "Report: No valid data available.";

        var total = values.Sum();
        var average = values.Average();
        return $"Report: Count = {values.Count}, Total = {total}, Average = {average:F2}.";
    }
}
