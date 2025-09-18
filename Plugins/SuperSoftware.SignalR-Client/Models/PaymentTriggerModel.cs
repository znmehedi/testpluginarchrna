namespace SuperSoftware.SignalR_Client.Models;

public class PaymentTriggerModel
{
    public string MessageId { get; set; }   
    public int TerminalCode { get; set; }
    public IList<CartItems> Items { get; set; }
}
