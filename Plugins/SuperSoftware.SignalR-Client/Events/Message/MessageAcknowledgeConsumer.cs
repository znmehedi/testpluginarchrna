using SuperSoftware.bridge.Events;

namespace SuperSoftware.SignalR_Client.Events.Message;

public class MessageAcknowledgeConsumer : IConsumer<MessageAcknowledgeEvent>
{
    public async Task HandleEventAsync(MessageAcknowledgeEvent eventMessage)
    {
        _ = Task.Run(async () => await Process(eventMessage));
        await Task.CompletedTask;
    }

    private async Task Process(MessageAcknowledgeEvent eventMessage) {
        /* Implementation */

        await Task.CompletedTask;
    }
}
