using Autofac;
using ClassLibrary1.Services;
using SuperSoftware.bridge.Modules;
using SuperSoftware.bridge.ServicesStartup;

namespace ClassLibrary1.Modules;
public class DependencyModule : IPluginModule
{
    public void Configure(ContainerBuilder builder)
    {
        builder.RegisterType<Startup>()
            .As<IInitializeService>()
            .InstancePerLifetimeScope();
        builder.RegisterType<ExecutionService>()
            .As<IExecutionService>()
            .InstancePerLifetimeScope();
    }
}
