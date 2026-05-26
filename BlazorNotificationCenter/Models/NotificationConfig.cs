namespace BlazorNotificationCenter.Models;

public sealed class NotificationConfig
{
    private int _defaultNumberOfNotifications = 5;
    private string _notificationStyle = NotificationStyles.Detailed;

    public int DefaultNumberOfNotifications
    {
        get => _defaultNumberOfNotifications;
        set => _defaultNumberOfNotifications = Math.Clamp(value, 1, 25);
    }

    public string NotificationStyle
    {
        get => _notificationStyle;
        set => _notificationStyle = NotificationStyles.Normalize(value);
    }

    public event Action? Changed;

    public void Update(int defaultNumberOfNotifications, string notificationStyle)
    {
        DefaultNumberOfNotifications = defaultNumberOfNotifications;
        NotificationStyle = notificationStyle;
        Changed?.Invoke();
    }
}

public static class NotificationStyles
{
    public const string Compact = "Compact";
    public const string Detailed = "Detailed";

    public static IReadOnlyList<string> All { get; } = new[] { Compact, Detailed };

    public static string Normalize(string? value)
    {
        return string.Equals(value, Compact, StringComparison.OrdinalIgnoreCase)
            ? Compact
            : Detailed;
    }
}
