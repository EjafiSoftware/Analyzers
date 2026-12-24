namespace Ejafi.Samples;

public static class SwitchMembers
{
    public static int Map(DayOfWeek day) => day switch { DayOfWeek.Monday => 1, _ => 0 };
}
