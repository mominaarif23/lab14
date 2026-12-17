namespace FactoryDP.Interfaces;

/// <summary>
/// Common contract for all notification channels created by the factory.
/// </summary>
public interface INotification
{
    void Send(string message);
}
