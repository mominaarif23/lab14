using FactoryDP.Factories;
using FactoryDP.Interfaces;

namespace FactoryDP;

internal class Program
{
    private static void Main(string[] args)
    {
        // Client requests notification channels from the factory without direct instantiation
        INotification emailNotifier = NotificationFactory.Create("email");
        emailNotifier.Send("Your order has shipped!");

        INotification smsNotifier = NotificationFactory.Create("sms");
        smsNotifier.Send("Your verification code is 4829.");

        // Demonstrate error handling for an unsupported channel
        try
        {
            INotification unknownNotifier = NotificationFactory.Create("push");
            unknownNotifier.Send("Test message");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
