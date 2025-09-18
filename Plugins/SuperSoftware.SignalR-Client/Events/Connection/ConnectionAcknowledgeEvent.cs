using SuperSoftware.SignalR_Client.Enums;

namespace SuperSoftware.SignalR_Client.Events.Connection;

public class ConnectionAcknowledgeEvent
{
    public DateTime CreatedAt { get; }
    public ConnectionStatus ConnectionStatus { get; }
    public string ConnectionStage { get; }
    public string SubscriberId { get; }
    public string? ConnectionId { get; }
    public object? Data { get; }

    public ConnectionAcknowledgeEvent(ConnectionStatus state, Guid subscriberId, object? data = null, string? connectionId = null)
    {
        CreatedAt = DateTime.UtcNow;
        ConnectionStage = state.ToString();
        ConnectionStatus = state;
        SubscriberId = subscriberId.ToString();
        Data = data;
        ConnectionId = connectionId;
    }
}
