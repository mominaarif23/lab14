using FactoryDP.Interfaces;
using FactoryDP.Notifications;

namespace FactoryDP.Factories;

/// <summary>
/// Factory responsible for instantiating INotification implementations by channel name.
/// </summary>
public static class NotificationFactory
{
    public static INotification Create(string channel)
    {
        if (string.IsNullOrWhiteSpace(channel))
            throw new ArgumentException("Notification channel cannot be empty.", nameof(channel));

        return channel.Trim().ToLowerInvariant() switch
        {
            "email" => new EmailNotification(),
            "sms" => new SmsNotification(),
            _ => throw new ArgumentException($"Unsupported channel: {channel}", nameof(channel))
        };
    }
}
