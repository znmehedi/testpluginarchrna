using SuperSoftware.SignalR_Client.Models;

namespace SuperSoftware.SignalR_Client.Services;

public interface IPaymentMethod
{
    Task ProcessPaymentRequestAsync(PaymentTriggerModel model);
}
