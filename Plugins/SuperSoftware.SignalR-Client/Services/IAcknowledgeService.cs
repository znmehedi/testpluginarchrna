namespace SuperSoftware.SignalR_Client.Services;

public interface IAcknowledgeService
{
    Task OnConnectionEstablished();
    Task OnConnectionLost();
    Task OnConnectionReconnect();
    Task OnMessageSucceed();
}
