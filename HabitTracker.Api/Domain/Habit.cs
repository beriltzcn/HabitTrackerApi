namespace HabitTracker.Api.Domain;


public sealed class Habit
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int TargetDaysPerWeek { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private readonly List<HabitCompletion> _completions = [];
    public IReadOnlyCollection<HabitCompletion> Completions => _completions.AsReadOnly();

    private Habit() { }

    public static Habit Create(string title, string? description, int targetDaysPerWeek)
    {
        return new Habit
        {
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            TargetDaysPerWeek = targetDaysPerWeek,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(string title, string? description, int targetDaysPerWeek)
    {
        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        TargetDaysPerWeek = targetDaysPerWeek;
    }
}