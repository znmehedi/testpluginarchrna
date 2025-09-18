namespace SuperSoftware.bridge.Events;

public interface IEventPublisher
{
    Task PublishAsync<TEvent>(TEvent eventMessage);
}
