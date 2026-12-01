namespace HeadsetSwitch.Tests;

public class UpdateScheduleTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Day = TimeSpan.FromHours(24);

    [Fact]
    public void IsDue_NeverChecked_True() => Assert.True(UpdateSchedule.IsDue(null, Now, Day));

    [Fact]
    public void IsDue_CheckedRecently_False() => Assert.False(UpdateSchedule.IsDue(Now.AddHours(-1), Now, Day));

    [Fact]
    public void IsDue_ExactlyAtInterval_True() => Assert.True(UpdateSchedule.IsDue(Now - Day, Now, Day));

    [Fact]
    public void IsDue_OneTickBeforeInterval_False() =>
        Assert.False(UpdateSchedule.IsDue(Now - Day + TimeSpan.FromTicks(1), Now, Day));

    [Fact]
    public void IsDue_LastCheckInFuture_True() =>
        Assert.True(UpdateSchedule.IsDue(Now.AddDays(3), Now, Day)); // clock moved back / corrupt value

    [Fact]
    public void IsDue_ZeroInterval_True() => Assert.True(UpdateSchedule.IsDue(Now, Now, TimeSpan.Zero));
}
