using HabitTracker.Api.Domain;

namespace HabitTracker.Tests;

public class HabitTests
{
    [Fact]
    public void Create_ShouldTrimTitle_AndConvertWhitespaceDescriptionToNull()
    {
        var habit = Habit.Create(" Su iç ", "   ", 7);

        Assert.Equal("Su iç", habit.Title);
        Assert.Null(habit.Description);
        Assert.Equal(7, habit.TargetDaysPerWeek);
    }

    [Fact]
    public void Update_ShouldTrimFields_AndChangeValues()
    {
        var habit = Habit.Create("Eski Başlık", null, 3);

        habit.Update(" Kitap Oku ", " Her akşam 20 sayfa ", 5);

        Assert.Equal("Kitap Oku", habit.Title);
        Assert.Equal("Her akşam 20 sayfa", habit.Description);
        Assert.Equal(5, habit.TargetDaysPerWeek);
    }

    [Fact]
    public void CompletionCreate_ShouldTrimNote_AndSetDate()
    {
        var date = new DateOnly(2026, 12, 3);

        var completion = HabitCompletion.Create(1, date, "  2.5L içtim  ");

        Assert.Equal(1, completion.HabitId);
        Assert.Equal(date, completion.CompletedAtUtc);
        Assert.Equal("2.5L içtim", completion.Note);
    }
}

