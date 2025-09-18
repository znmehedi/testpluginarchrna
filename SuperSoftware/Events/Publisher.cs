using Autofac;
using SuperSoftware.bridge.Events;

namespace SuperSoftware.Events;

public class Publisher : IEventPublisher
{
    private readonly ILifetimeScope _scope;

    public Publisher(ILifetimeScope scope)
    {
        _scope = scope;
    }

    public async Task PublishAsync<TEvent>(TEvent eventMessage)
    {
        var consumers = _scope.Resolve<IEnumerable<IConsumer<TEvent>>>();
        foreach (var consumer in consumers) 
            await consumer.HandleEventAsync(eventMessage);
    }
}
