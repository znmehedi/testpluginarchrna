namespace SuperSoftware.bridge.Events;

public interface IConsumer<TEvent>
{
    Task HandleEventAsync(TEvent eventMessage);
}
