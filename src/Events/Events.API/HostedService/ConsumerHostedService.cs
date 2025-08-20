
using Events.Infrastructure.CacheService;
using Events.Infrastructure.Messaging.Consumer;

namespace Events.API.HostedService
{
    public class ConsumerHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IHostApplicationLifetime _lifeTime;

        public ConsumerHostedService(IServiceScopeFactory serviceScopeFactory, IHostApplicationLifetime lifeTime)
        {
            _serviceScopeFactory = serviceScopeFactory;

            _lifeTime = lifeTime;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _lifeTime.ApplicationStarted.Register(() =>
            {
                Task.Run(async () =>
                {
                    try
                    {
                        using var scope = _serviceScopeFactory.CreateScope();
                        var consumer0 = scope.ServiceProvider.GetRequiredService<EventConsumer>();
                        var consumer1 = scope.ServiceProvider.GetRequiredService<ApplicationQueryConsumer>();
                        await consumer0.StartConsumingAsync(stoppingToken);
                        await consumer1.StartConsumingAsync(stoppingToken);


                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }, stoppingToken);
            });
            
        }
    }
}
