using Core.Abstractions;

namespace Core.Notifications;

public sealed class FileSink(string filePath) : INotificationSink
{
    private readonly string _filePath = filePath;

    public void Notify(string message)
    {
        string? dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        File.AppendAllText(_filePath, $"[Sink File] {message}{Environment.NewLine}");
    }
}
