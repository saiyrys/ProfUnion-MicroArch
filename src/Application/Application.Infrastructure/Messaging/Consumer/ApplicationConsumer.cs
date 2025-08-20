using Application.Infrastructure.CacheService;
using Application.Shared.Dto;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Infrastructure.Messaging.Consumer
{
    public class ApplicationConsumer
    {
        private readonly IConsumer<string, string> _consumer;

        public ApplicationConsumer(IConfiguration configuration)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                GroupId = configuration["Kafka:Group"],
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            _consumer = new ConsumerBuilder<string, string>(config).Build();
        }

        public async Task StartConsumingAsync(CancellationToken cancellation)
        {
            Console.WriteLine("Consumer started. Waiting for message...");

            _consumer.Subscribe("application-response-topic");

            while (!cancellation.IsCancellationRequested)
            {
                var message = _consumer.Consume(cancellation);

                if (message.Topic == "application-response-topic")
                {
                    await ProcessMessage(message);
                }
            }
        }

        private async Task ProcessMessage(ConsumeResult<string, string> message)
        {
            try
            {
                var deserializedEventData = JsonSerializer.Deserialize<ApplicationEventCacheDto>(message.Message.Value);
                
                var deserializedUserData = JsonSerializer.Deserialize<ApplicationUserCacheDto>(message.Message.Value);


                if (deserializedEventData == null || deserializedUserData == null)
                {
                    Console.WriteLine("Received null payload.");
                    return;
                }

                if(message.Message.Key == "get-event-data")
                {
                    ApplicationCache.UpdateEventCache(deserializedEventData);
                }
                if(message.Message.Key == "get-user-data")
                {
                    ApplicationCache.UpdateUserCache(deserializedUserData);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during consumption: {ex.Message}");
            }
        }
    }
}
