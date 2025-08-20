using Users.Infrastructure.Messaging.Consumer;

namespace Users.API.HostedService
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
        protected override async Task ExecuteAsync(CancellationToken cancellation)
        {
            _lifeTime.ApplicationStarted.Register(() =>
            {
                Task.Run(async () =>
                {
                    try
                    {
                        using var scope = _serviceScopeFactory.CreateScope();

                        var consumer = scope.ServiceProvider.GetRequiredService<ApplicationQueryConsumer>();

                        await consumer.ApplicationData(cancellation);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }, cancellation);
            });
        }
    }
}
