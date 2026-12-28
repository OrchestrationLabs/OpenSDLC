using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.CodeRules;

public sealed class ClockReadTests
{
    private const string AnyFile = "Any.cs";

    [Fact]
    public async Task NoProductionFileReadsTheSystemClock()
    {
        var files = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var file in SourceFiles.ProductionCSharp())
        {
            var path = Path.Combine(SourceFiles.RepositoryRoot, file);
            files[file] = await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken);
        }

        Assert.NotEmpty(files);
        Violations.AssertNone(ClockReads.In(files));
    }

    [Theory]
    [InlineData("_ = DateTime.Now;", "System.DateTime.Now")]
    [InlineData("_ = DateTime.UtcNow;", "System.DateTime.UtcNow")]
    [InlineData("_ = DateTime.Today;", "System.DateTime.Today")]
    [InlineData("_ = DateTimeOffset.Now;", "System.DateTimeOffset.Now")]
    [InlineData("_ = DateTimeOffset.UtcNow;", "System.DateTimeOffset.UtcNow")]
    [InlineData("_ = System.DateTime.UtcNow;", "System.DateTime.UtcNow")]
    [InlineData("_ = global::System.DateTimeOffset.UtcNow.AddDays(1);", "System.DateTimeOffset.UtcNow")]
    [InlineData("using Clock = System.DateTime; _ = Clock.Now;", "System.DateTime.Now")]
    [InlineData("using static System.DateTime; _ = UtcNow;", "System.DateTime.UtcNow")]
    [InlineData("_ = TimeProvider.System;", "System.TimeProvider.System")]
    [InlineData("_ = Environment.TickCount;", "System.Environment.TickCount")]
    [InlineData("_ = Environment.TickCount64;", "System.Environment.TickCount64")]
    [InlineData("_ = new System.Diagnostics.Stopwatch();", "System.Diagnostics.Stopwatch..ctor")]
    [InlineData("_ = System.Diagnostics.Stopwatch.StartNew();", "System.Diagnostics.Stopwatch.StartNew")]
    [InlineData("_ = System.Diagnostics.Stopwatch.GetTimestamp();", "System.Diagnostics.Stopwatch.GetTimestamp")]
    [InlineData("_ = System.Diagnostics.Stopwatch.GetElapsedTime(0);", "System.Diagnostics.Stopwatch.GetElapsedTime")]
    [InlineData("Thread.Sleep(1);", "System.Threading.Thread.Sleep")]
    [InlineData("_ = new Timer(_ => { });", "System.Threading.Timer..ctor")]
    [InlineData("_ = new System.Timers.Timer();", "System.Timers.Timer..ctor")]
    [InlineData("await Task.Delay(1);", "System.Threading.Tasks.Task.Delay")]
    [InlineData("await Task.Delay(TimeSpan.Zero, CancellationToken.None);", "System.Threading.Tasks.Task.Delay")]
    [InlineData("await Task.Delay(new ConfigurationManager().GetValue<int>(string.Empty));", "System.Threading.Tasks.Task.Delay")]
    [InlineData("await Task.FromResult(1).WaitAsync(TimeSpan.Zero);", "System.Threading.Tasks.Task.WaitAsync")]
    [InlineData("PeriodicTimer timer = new(TimeSpan.Zero);", "System.Threading.PeriodicTimer..ctor")]
    [InlineData("_ = new CancellationTokenSource(1);", "System.Threading.CancellationTokenSource..ctor")]
    [InlineData("new CancellationTokenSource().CancelAfter(1);", "System.Threading.CancellationTokenSource.CancelAfter")]
    public void AReadOfTheSystemClockIsReported(string source, string member) =>
        Assert.Equal([$"{AnyFile}: {member}"], ReadsIn(AnyFile, source));

    [Theory]
    [InlineData("time.GetUtcNow()")]
    [InlineData("time.GetElapsedTime(time.GetTimestamp())")]
    [InlineData("time.CreateTimer(_ => { }, null, TimeSpan.Zero, TimeSpan.Zero)")]
    [InlineData("Task.Delay(TimeSpan.Zero, time, CancellationToken.None)")]
    [InlineData("Task.CompletedTask.WaitAsync(TimeSpan.Zero, time)")]
    [InlineData("Task.CompletedTask.WaitAsync(CancellationToken.None)")]
    [InlineData("new PeriodicTimer(TimeSpan.Zero, time)")]
    [InlineData("new CancellationTokenSource(TimeSpan.Zero, time)")]
    [InlineData("new CancellationTokenSource()")]
    [InlineData("DateTime.UnixEpoch")]
    public void AnInjectedClockIsAllowed(string expression) =>
        Assert.Empty(ReadsIn(AnyFile, $"class Rule(TimeProvider time) {{ object Use() => {expression}; }}"));

    [Theory]
    [InlineData("src/backend/OpenSDLC.Api/Program.cs", "TimeProvider.System", true)]
    [InlineData("src/backend/OpenSDLC.Api/Program.cs", "DateTime.UtcNow", false)]
    [InlineData("src/backend/OpenSDLC.AppHost/Program.cs", "TimeProvider.System", false)]
    public void OnlyTheHostMayNameTheSystemProvider(string file, string expression, bool allowed) =>
        Assert.Equal(allowed, ReadsIn(file.Replace('/', Path.DirectorySeparatorChar), $"_ = {expression};").Count == 0);

    private static IReadOnlyList<string> ReadsIn(string file, string source) =>
        ClockReads.In(new Dictionary<string, string>(StringComparer.Ordinal) { [file] = source });
}
