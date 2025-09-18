using SuperSoftware.bridge.Events;

namespace SuperSoftware.SignalR_Client.Events.Connection;

public class ConnectionAcknowledgeConsumer : IConsumer<ConnectionAcknowledgeEvent>
{
    public async Task HandleEventAsync(ConnectionAcknowledgeEvent eventMessage)
    {
        _ = Task.Run(async () => await Process(eventMessage));
        await Task.CompletedTask;
    }

    private async Task Process(ConnectionAcknowledgeEvent eventMessage)
    {
        /* Implementation */
        Console.WriteLine($"Connection Status: {eventMessage.ConnectionStatus} - Subscriber Id: {eventMessage.SubscriberId} - At: {eventMessage.CreatedAt}");
        await Task.CompletedTask;
    }
}
