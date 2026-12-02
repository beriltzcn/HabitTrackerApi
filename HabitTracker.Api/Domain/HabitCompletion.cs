namespace HabitTracker.Api.Domain;

public sealed class HabitCompletion
{
    public int Id { get; private set; }
    public int HabitId { get; private set; }
    public DateOnly CompletedAtUtc { get; private set; }
    public string? Note { get; private set; }

    public Habit Habit { get; private set; } = null!;

    private HabitCompletion() { }
    
    public static HabitCompletion Create(int habitId, DateOnly completedDate, string? note = null)
    {
        return new HabitCompletion
        {
            HabitId = habitId,
            CompletedAtUtc = completedDate,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
        };
    }
}