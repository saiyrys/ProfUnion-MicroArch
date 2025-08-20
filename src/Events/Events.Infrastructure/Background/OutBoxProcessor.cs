/*using Confluent.Kafka;
using Events.Infrastructure.Data;
using Events.Infrastructure.Messaging.Consumer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Security.Cryptography;
using System.Text.Json;


namespace Events.Infrastructure.Background
{
    public class OutBoxProcessor : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IProducer<string, string> _kafkaProducer;
        *//*private readonly EventDataReadyConsumer _dataReady;*//*

        public OutBoxProcessor(IServiceScopeFactory scopeFactory, IProducer<string, string> kafkaProducer*//*, EventDataReadyConsumer dataReady*//*)
        {
            _scopeFactory = scopeFactory;
            _kafkaProducer = kafkaProducer;
            *//*_dataReady = dataReady;*//*
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var outboxes = await context.OutBox
                    .Where(m => !m.Processed)
                    .OrderBy(m => m.CreatedAt)
                    .ToListAsync(stoppingToken);

                foreach(var outbox in outboxes)
                {
                    try
                    {
                        // Здесь проверяем флаг еще раз для каждого сообщения
                        if (!outbox.Processed)
                        {
                            var message = new Message<string, string>
                            {
                                Key = outbox.EventType,
                                Value = outbox.Payload
                            };

                            // Отправляем в Kafka
                            var result = await _kafkaProducer.ProduceAsync(message.Key, message);
                            
                            if(EventDataReadyConsumer.CreateTopic(stoppingToken))
                            {
                                outbox.Processed = true;
                            }
                            else
                            {
                                outbox.Processed = false;
                            }

                            // Сохраняем изменения в базе данных
                            await context.SaveChangesAsync(stoppingToken);
                        }

                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine($"Ошибка при обработке Outbox: {ex.Message}");
                    }
                }
               

                await Task.Delay(5000, stoppingToken);
            }
    }   }
}
*/