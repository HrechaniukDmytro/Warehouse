using Core.Abstractions;

namespace Core.Notifications;

public sealed class ConsoleSink : INotificationSink
{
    public void Notify(string message) => Console.WriteLine($"[Sink Console] {message}");
}
