using Autofac;
using Autofac.Extensions.DependencyInjection;
using SuperSoftware;
using SuperSoftware.Modules;

var builder = Host.CreateApplicationBuilder(args);

builder.ConfigureContainer(new AutofacServiceProviderFactory(containerBuilder =>
{
    containerBuilder.RegisterModule<DependencyModule>();
}));

#region Log

builder.Logging.AddDebug();
if (builder.Environment.IsDevelopment())
    builder.Logging.AddConsole();

#endregion

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
