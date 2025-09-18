using ClassLibrary1.Services;
using SuperSoftware.bridge.ServicesStartup;

namespace ClassLibrary1
{
    public class Startup : IInitializeService
    {
        private readonly IExecutionService _executionService;
        public Startup(IExecutionService executionService)
        {
            _executionService = executionService;
        }
        public Task Start()
        {
            _ = Task.Run(async() => {
                await _executionService.ExecuteAsync();
            });
            return Task.CompletedTask;
        }
    }
}
