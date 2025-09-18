using Autofac;

namespace SuperSoftware.bridge.Modules;

public interface IPluginModule
{
    void Configure(ContainerBuilder builder);
}
