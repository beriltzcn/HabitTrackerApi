using HabitTracker.Api.Domain;

namespace HabitTracker.Tests;

public class HabitTests
{
    [Fact]
    public void Create_ShouldTrimTitle_AndConvertWhitespaceDescriptionToNull()
    {
        var habit = Habit.Create(" Drink Water ", "   ", 7);

        Assert.Equal("Drink Water", habit.Title);
        Assert.Null(habit.Description);
        Assert.Equal(7, habit.TargetDaysPerWeek);
    }

    [Fact]
    public void Update_ShouldTrimFields_AndChangeValues()
    {
        var habit = Habit.Create("Old Title", null, 3);

        habit.Update(" Read a Book ", " 20 pages every evening ", 5);

        Assert.Equal("Read a Book", habit.Title);
        Assert.Equal("20 pages every evening", habit.Description);
        Assert.Equal(5, habit.TargetDaysPerWeek);
    }

    [Fact]
    public void CompletionCreate_ShouldTrimNote_AndSetDate()
    {
        var date = new DateOnly(2026, 12, 3);

        var completion = HabitCompletion.Create(1, date, "  Drank 2.5L  ");

        Assert.Equal(1, completion.HabitId);
        Assert.Equal(date, completion.CompletedAtUtc);
        Assert.Equal("Drank 2.5L", completion.Note);
    }
}

