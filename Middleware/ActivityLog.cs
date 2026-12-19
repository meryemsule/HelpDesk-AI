namespace ChatBotApi.Middleware;

public record Activity(DateTimeOffset At, string Method, string Route, int Status, long Ms, string? UserId, int? Target);
public sealed class ActivityLog
{
    private readonly Queue<Activity> entries = new();
    public void Add(Activity row)
    {
        lock (entries)
        {
            if (entries.Count >= 200) entries.Dequeue();
            entries.Enqueue(row);
        }
    }
    public Activity[] Recent()
    {
        lock (entries) return entries.Reverse().ToArray();
    }
}
