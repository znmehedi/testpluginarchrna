using SuperSoftware.Services;

namespace SuperSoftware
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IExecutionService _executionService;

        public Worker(ILogger<Worker> logger, IExecutionService executionService)
        {
            _logger = logger;
            _executionService = executionService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _ = Task.Run(async () => await _executionService.ExecuteAsync());
                _logger.LogInformation("Fire and forget started");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Task Run Failed. {ex.Message}", ex);
            }
            finally
            {
                await Task.CompletedTask;
            }
        }
    }
}
