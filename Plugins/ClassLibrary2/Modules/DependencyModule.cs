using Autofac;
using ClassLibrary2.Services;
using SuperSoftware.bridge.Modules;
using SuperSoftware.bridge.ServicesStartup;

namespace ClassLibrary2.Modules;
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
