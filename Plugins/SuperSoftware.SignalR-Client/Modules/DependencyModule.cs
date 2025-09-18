using Autofac;
using SuperSoftware.bridge.Events;
using SuperSoftware.bridge.Modules;
using SuperSoftware.bridge.ServicesStartup;
using SuperSoftware.SignalR_Client.Events.Connection;
using SuperSoftware.SignalR_Client.Events.Message;
using SuperSoftware.SignalR_Client.Services;
using System.Reflection;
using System.Runtime.InteropServices;

namespace SuperSoftware.SignalR_Client.Modules
{
    public class DependencyModule : IPluginModule
    {
        public void Configure(ContainerBuilder builder)
        {
            
            builder.RegisterType<ConnectionAcknowledgeConsumer>()
                .As<IConsumer<ConnectionAcknowledgeEvent>>()
                .InstancePerLifetimeScope();
            builder.RegisterType<MessageAcknowledgeConsumer>()
                .As<IConsumer<MessageAcknowledgeEvent>>()
                .InstancePerLifetimeScope();
            
            builder.RegisterType<Startup>()
                .As<IInitializeService>()
                .InstancePerLifetimeScope();
            builder.RegisterType<SubscriberService>()
                .As<ISubscriberService>()
                .InstancePerLifetimeScope();

            builder.RegisterType<PosBuddyPaymentMethod>()
                .As<IPaymentMethod>()
                .InstancePerLifetimeScope();
            var currentDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var ecentricLibPath = Path.Combine(currentDirectory, "ExtraLibs", "Ecentric.PosBuddyClient.dll");
            if(File.Exists(ecentricLibPath))
            {
                Assembly.LoadFile(ecentricLibPath);
                //NativeLibrary.Load(ecentricLibPath);
                //NativeLibrary.Load(ecentricLibPath); //System.Runtime.Loader.AssemblyLoadContext.Default.LoadFromAssemblyPath(ecentricLibPath);
            }
            else
            {
                Console.WriteLine($"Ecentric.PosBuddyClient.dll not found at path: {ecentricLibPath}");
            }
        }
    }
}
