using Autofac;
using SuperSoftware.bridge.Events;
using SuperSoftware.Events;
using SuperSoftware.Loader;
using SuperSoftware.Services;

namespace SuperSoftware.Modules;

public class DependencyModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<ExecutionService>()
            .As<IExecutionService>()
            .InstancePerLifetimeScope();
        
        builder.Register();

        builder.RegisterType<Publisher>()
            .As<IEventPublisher>()
            .SingleInstance();

        base.Load(builder);
    }
}
