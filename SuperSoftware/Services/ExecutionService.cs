
using Autofac;
using SuperSoftware.bridge.ServicesStartup;

namespace SuperSoftware.Services
{
    internal class ExecutionService : IExecutionService
    {
        private readonly ILogger<ExecutionService> _logger;
        private readonly ILifetimeScope _scope;
        private readonly List<IInitializeService> _services;
        public ExecutionService(ILogger<ExecutionService>logger,
            ILifetimeScope scope)
        {
            _logger = logger;
            _scope = scope;
            _services = new List<IInitializeService>();
        }
       
        public async Task ExecuteAsync()
        {
            using (var scope = _scope.BeginLifetimeScope()) {
                var initializableServices = _scope.Resolve<IEnumerable<IInitializeService>>().ToList();
                _logger.LogInformation($"Found {initializableServices.Count} initializable services");

                foreach (var service in initializableServices) {
                    await service.Start();
                }
            }
        }
    }
}
