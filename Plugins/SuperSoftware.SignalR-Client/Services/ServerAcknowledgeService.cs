using SuperSoftware.bridge.Events;
using SuperSoftware.SignalR_Client.Events.Message;
namespace SuperSoftware.SignalR_Client.Services;

public class ServerAcknowledgeService : IAcknowledgeService
{
    private readonly IEventPublisher _eventPublisher;

    public ServerAcknowledgeService(IEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;
    }

    public async Task OnConnectionEstablished()
    {
        await Task.CompletedTask;
    }

    public async Task OnConnectionLost()
    {
        await Task.CompletedTask;
    }

    public async Task OnConnectionReconnect()
    {
        await Task.CompletedTask;
    }

    public async Task OnMessageSucceed()
    {
       
    }
}
