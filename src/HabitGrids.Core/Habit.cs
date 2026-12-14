namespace HabitGrids.Core;

public class Habit(string name)
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; } = name;
    private readonly Dictionary<DateOnly, int> _completions = new();

    public int GetCount(DateOnly date) => _completions.GetValueOrDefault(date, 0);

    public void Log(DateOnly date)
    {
        var currentCount = GetCount(date);
        _completions[date] = currentCount + 1;
    }
}