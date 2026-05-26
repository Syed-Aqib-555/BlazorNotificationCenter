namespace BlazorNotificationCenter.Models;

public sealed record NotificationItem(
    int Id,
    string Title,
    string Message,
    string Detail,
    string Category,
    string Priority,
    string Source,
    DateTimeOffset CreatedAt);
