using Autofac;
using Autofac.Core;
using SuperSoftware.bridge.Modules;
using System.Reflection;

namespace SuperSoftware.Loader
{
    public static class PluginRegistration
    {
        public static ContainerBuilder Register(this ContainerBuilder builder) {
            var pluginsPath = Path.Combine(Directory.GetCurrentDirectory(), "Plugins");
            if (!Directory.Exists(pluginsPath))
                return builder;
            string[] directories = Directory.GetDirectories(pluginsPath);
            foreach (string directory in directories) { 
                 builder.ProjectRegister(directory);
            }
            return builder;
        }

        private static ContainerBuilder ProjectRegister(this ContainerBuilder builder, string projectBuildPath)
        {
            string[] allDlls = Directory.GetFiles(projectBuildPath, "*.dll", SearchOption.AllDirectories)
                .Where(x=>!x.EndsWith("SuperSoftware.bridge.dll")).ToArray();
            foreach (string dll in allDlls) { 
                var assembly = Assembly.LoadFrom(dll);
                var moduleTypes = assembly.GetTypes().Where(t => typeof(IPluginModule).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface);

                foreach (var moduleType in moduleTypes) { 
                    if(Activator.CreateInstance(moduleType) is IPluginModule module)
                    {
                        module.Configure(builder);
                    }
                }
            }
            return builder;
        }
    }
}
