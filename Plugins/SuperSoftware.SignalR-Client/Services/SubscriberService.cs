using Microsoft.AspNetCore.SignalR.Client;
//using Newtonsoft.Json;
using SuperSoftware.bridge.Events;
using SuperSoftware.SignalR_Client.Enums;
using SuperSoftware.SignalR_Client.Events.Connection;
using SuperSoftware.SignalR_Client.Events.Message;
using SuperSoftware.SignalR_Client.Models;
using System.Text.Json;

namespace SuperSoftware.SignalR_Client.Services;

public class SubscriberService : ISubscriberService
{
    private HubConnection _connection;
    private readonly Guid _subscriberId;
    private readonly IEventPublisher _eventPublisher;
    private readonly IPaymentMethod _paymentMethod;

    public SubscriberService(IEventPublisher eventPublisher, 
        IPaymentMethod paymentMethod)
    {
        _eventPublisher = eventPublisher;
        _subscriberId = Guid.NewGuid();
        _paymentMethod = paymentMethod;
    }


    public async Task ConnectAsync()
    {
        try
        {
            string url = "https://rna-replica-posbuddy-bwhmesazgse0fmhy.canadacentral-01.azurewebsites.net/";// "https://localhost:7129/";
            string hubUrl = $"{url}PaymentHub";
            _connection = new HubConnectionBuilder()
                .WithUrl(hubUrl)
                .WithAutomaticReconnect()
                .Build();
        }
        catch (Exception ex) { 
            var x = ex.Message; 
            Console.WriteLine(x);
        }
        
        _connection.Closed += async (error) =>
        {
            await _eventPublisher.PublishAsync(new ConnectionAcknowledgeEvent(ConnectionStatus.Disconnected, _subscriberId, data: error));
            await Task.Delay(10);
            await StartAsync();
        };

        _connection.Reconnecting += async (error) =>
        {
           await _eventPublisher.PublishAsync(new ConnectionAcknowledgeEvent(ConnectionStatus.ReConnecting, _subscriberId, data: error));
        };

        _connection.Reconnected += async (msg) =>
        {
            await _eventPublisher.PublishAsync(new ConnectionAcknowledgeEvent(ConnectionStatus.ReConnected, _subscriberId, data: msg));
        };

        _connection.On<string, string>("PaymentTrigger", async (messageId, payload) =>
        {
            await HandlePaymentTriggerAsync(messageId, payload);
        });


        
        await this.StartAsync();
    }

    private async Task HandlePaymentTriggerAsync(string messageId, string payload)
    {
        await _eventPublisher.PublishAsync(new MessageAcknowledgeEvent(_subscriberId, messageId));
        try
        {
            var model = JsonSerializer.Deserialize<PaymentTriggerModel>(payload);//JsonConvert.DeserializeObject<PaymentTriggerModel>(payload);
            Console.WriteLine(payload);
            await _paymentMethod.ProcessPaymentRequestAsync(model);
        }
        catch (JsonException)
        {
            await _eventPublisher.PublishAsync(new MessageAcknowledgeEvent(_subscriberId, messageId, data: "Json Serialize error occured"));
        }
    }

    private async Task StartAsync()
    {
        while (true)
        {
            try
            {
                if (_connection == null)
                    throw new InvalidOperationException("Connection is not initialized.");
                await _connection.StartAsync();
                await _eventPublisher.PublishAsync(new ConnectionAcknowledgeEvent(ConnectionStatus.Connected, _subscriberId));
                break;
            }
            catch (Exception ex)
            {
                await _eventPublisher.PublishAsync(new ConnectionAcknowledgeEvent(ConnectionStatus.ConnectingFailed, _subscriberId, data: ex));
                await Task.Delay(TimeSpan.FromSeconds(1));
            }
        }
    }
}
