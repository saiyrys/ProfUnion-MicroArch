using Confluent.Kafka;
using Events.Infrastructure.Data.Repositories;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Events.Infrastructure.Messaging.Consumer
{
    public class ApplicationQueryConsumer
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly IProducer<string, string> _producer;

        private readonly string _responseTopic;

        private readonly IEventRepository _repository;

        public ApplicationQueryConsumer(IConfiguration configuration, IEventRepository repository)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                GroupId = "application-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            var producerConfig = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"]
            };

            _consumer = new ConsumerBuilder<string, string>(config).Build();
            _producer = new ProducerBuilder<string, string>(producerConfig).Build();
            _responseTopic = "application-response-topic";
            _repository = repository;
            
        }

        public async Task StartConsumingAsync(CancellationToken cancellation)
        {
            _consumer.Subscribe("get-application-event-data-topic");

            try
            {
                while (!cancellation.IsCancellationRequested)
                {
                    var data = _consumer.Consume(cancellation);

                    var events = await _repository.GetEvents();

                    var Titles = events.Select(e => new
                    {
                        e.EventId,
                        e.Title
                    }).ToList();

                    var serialize = JsonSerializer.Serialize(Titles);

                    await _producer.ProduceAsync(_responseTopic, new Message<string, string>
                    {
                        Key = "get-event-data",
                        Value = serialize
                    });
                }

                Console.WriteLine("Успешно");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                _consumer.Close();
            }
        }
    }
}
