using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Infrastructure.Messaging.Producer
{
    public class ApplicationProducer
    {
        private readonly IProducer<string, string> _producer;
        private readonly string _EventTopic;
        private readonly string _UserTopic;

        

        public ApplicationProducer(IConfiguration configuration)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"]
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
            _EventTopic = "get-application-event-data-topic";
            _UserTopic = "get-application-user-data-topic";
        }


        public async Task ProduceApplicationData()
        {
            await ProduceApplicationUserData();
            await ProduceApplicationEventData();
        }

        private async Task ProduceApplicationEventData()
        {
            string correlationId = "get-user-data";
            await _producer.ProduceAsync(_EventTopic, new Message<string, string>
            {
                Key = correlationId,
                Value = "GetData"
            });
        }

        private async Task ProduceApplicationUserData()
        {
            string correlationId = "get-event-data";
            await _producer.ProduceAsync(_UserTopic, new Message<string, string>
            {
                Key = correlationId,
                Value = "GetData"
            });
        }
    }
}
