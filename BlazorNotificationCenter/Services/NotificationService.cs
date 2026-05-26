using BlazorNotificationCenter.Models;

namespace BlazorNotificationCenter.Services;

public sealed class NotificationService
{
    private static readonly NotificationTemplate[] Templates =
    [
        new("Payment received", "A new invoice payment was captured.", "Invoice INV-2408 was paid through the customer portal and is ready for reconciliation.", "Finance", "High", "Billing"),
        new("Booking confirmed", "A guest booking has moved to confirmed.", "Room 304 was confirmed for the upcoming weekend after the deposit check completed.", "Bookings", "Medium", "Reservations"),
        new("Profile updated", "A customer changed account details.", "Contact preferences and phone verification were updated for a returning customer.", "Customer", "Low", "Accounts"),
        new("Inventory alert", "One notification template needs review.", "The low-stock alert crossed the warning threshold and should be reviewed by operations.", "Operations", "High", "Inventory"),
        new("Support note", "A ticket received a new internal reply.", "The support team added a follow-up note and assigned the ticket to the next available specialist.", "Support", "Medium", "Help Desk"),
        new("Report ready", "The daily activity report is available.", "The scheduled notification summary finished processing with no failed delivery attempts.", "Analytics", "Low", "Reports")
    ];

    private readonly NotificationConfig _config;

    public NotificationService(NotificationConfig config)
    {
        _config = config;
    }

    public async Task<IReadOnlyList<NotificationItem>> GetNotificationsAsync(int numberOfNotifications)
    {
        var count = numberOfNotifications > 0
            ? numberOfNotifications
            : _config.DefaultNumberOfNotifications;

        count = Math.Clamp(count, 1, 25);
        await Task.Delay(140);

        var now = DateTimeOffset.Now;

        return Enumerable.Range(0, count)
            .Select(index =>
            {
                var template = Templates[index % Templates.Length];
                return new NotificationItem(
                    index + 1,
                    template.Title,
                    template.Message,
                    template.Detail,
                    template.Category,
                    template.Priority,
                    template.Source,
                    now.AddMinutes(-(index * 7 + 2)));
            })
            .ToList();
    }

    private sealed record NotificationTemplate(
        string Title,
        string Message,
        string Detail,
        string Category,
        string Priority,
        string Source);
}
