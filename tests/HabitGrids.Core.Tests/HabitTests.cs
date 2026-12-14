namespace HabitGrids.Core.Tests;

public class HabitTests
{
    [Fact]
    public void GetCount_NeverLogged_ReturnsZero()
    {
        var habit = new Habit("test_habit");
        var date = new DateOnly(2026, 2, 26);

        Assert.Equal(0, habit.GetCount(date));
    }

    [Fact]
    public void Log_Once_CountIsOne()
    {
        var habit = new Habit("test_habit");
        var date = new DateOnly(2026, 2, 26);

        habit.Log(date);

        Assert.Equal(1, habit.GetCount(date));
    }

    [Fact]
    public void Log_TwiceSameDate_CountIsTwo()
    {
        var habit = new Habit("test_habit");
        var date = new DateOnly(2026, 2, 26);

        habit.Log(date);
        habit.Log(date);

        Assert.Equal(2, habit.GetCount(date));
    }

    [Fact]
    public void Log_OneDate_OtherDateUnaffected()
    {
        var habit = new Habit("test_habit");
        var date1 = new DateOnly(2026, 2, 26);
        var date2 = new DateOnly(2026, 2, 27);

        habit.Log(date1);

        Assert.Equal(1, habit.GetCount(date1));
        Assert.Equal(0, habit.GetCount(date2));
    }
}