using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Users.Infrastructure.Repositories;

namespace Users.Infrastructure.Messaging.Consumer
{
    public class ApplicationQueryConsumer
    {
        private readonly IProducer<string, string> _producer;

        private readonly IConsumer<string, string> _consumer;

        private readonly string _responseTopic;

        private readonly IUserRepository _userRepository;

        public ApplicationQueryConsumer(IConfiguration configuration, IUserRepository userRepositiry)
        {
            _userRepository = userRepositiry;

            var config = new ConsumerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                GroupId = "application-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            _consumer = new ConsumerBuilder<string, string>(config).Build();

            var producerConfig = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"]
            };

            _producer = new ProducerBuilder<string, string>(producerConfig).Build();

            _responseTopic = "application-response-topic";
        }

        public async Task ApplicationData(CancellationToken cancellation)
        {
            Console.WriteLine("Consumer started. Waiting for message...");

            _consumer.Subscribe("get-application-user-data-topic");

            try
            {
                while (!cancellation.IsCancellationRequested)
                {
                    var data = _consumer.Consume(cancellation);

                    var users = await _userRepository.GetAllUser();

                    var fullName = users.Select(u => new
                    {
                        u.userId,
                        u.firstName,
                        u.middleName,
                        u.lastName
                    }).ToList();

                    var serialize = JsonSerializer.Serialize(fullName);

                    await _producer.ProduceAsync(_responseTopic, new Message<string, string>
                    {
                        Key = "get-user-data",
                        Value = serialize
                    });
                }
            }
            catch(Exception ex)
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
