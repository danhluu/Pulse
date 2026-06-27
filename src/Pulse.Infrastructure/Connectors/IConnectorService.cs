namespace Pulse.Infrastructure.Connectors;

public interface IConnectorService
{
    Task StartAsync();
    bool IsConnected { get; }
    string ConnectorName { get; }
}
