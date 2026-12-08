namespace MiniProject.Modules;

/// <summary>Validates and processes a collection of integer values.</summary>
public class DataProcessor
{
    public IReadOnlyList<int> Process(IEnumerable<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.Where(value => value >= 0).OrderBy(value => value).ToList();
    }
}
