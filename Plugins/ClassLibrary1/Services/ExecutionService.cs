using Microsoft.Extensions.Logging;

namespace ClassLibrary1.Services;
internal class ExecutionService : IExecutionService
{
    private readonly ILogger<ExecutionService> _logger;
    public ExecutionService(ILogger<ExecutionService>logger)
    {
        _logger = logger;
    }
   
    public async Task ExecuteAsync()
    {
        while (true)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running ClassLibrary1 at: {time}", DateTimeOffset.Now);
            }
            await Task.Delay(1000);
        }
    }
}
