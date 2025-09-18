using SuperSoftware.bridge.ServicesStartup;
using SuperSoftware.SignalR_Client.Services;

namespace SuperSoftware.SignalR_Client
{
    public class Startup : IInitializeService
    {
        private readonly ISubscriberService _subscriberService;

        public Startup(ISubscriberService subscriberService)
        {
            _subscriberService = subscriberService;
        }

        public async Task Start()
        {
            _ = Task.Run(async () =>
            {
                await _subscriberService.ConnectAsync();
            });
        }
    }
}
