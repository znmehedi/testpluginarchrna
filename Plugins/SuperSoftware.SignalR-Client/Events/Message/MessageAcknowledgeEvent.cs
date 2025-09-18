namespace SuperSoftware.SignalR_Client.Events.Message;

public class MessageAcknowledgeEvent
{
    public string SubscriberId { get; }
    public string? ConnectionId { get; }
    public string MessageId { get; }
    public DateTime CreatedAt { get; }
    public object? Data { get; }

    public MessageAcknowledgeEvent(Guid subscriberId, string messageId, object? data = null, string? connectionId = null)
    {
        SubscriberId = subscriberId.ToString();
        MessageId  = messageId;
        CreatedAt = DateTime.UtcNow;
        Data = data;
        ConnectionId = connectionId;
    }
}
