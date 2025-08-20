using Confluent.Kafka;
using Events.Application.Interfaces.IService;
using Events.Domain.Builder;
using Events.Domain.Interface;
using Events.Domain.Models;
using Events.Infrastructure.Data.Repositories;
using Events.Infrastructure.Messaging.Consumer;
using Events.Shared.Dto;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Events.Application.Services
{
    public class EventWriterService : IEventWriterService
    {
        private readonly IEventProducer _eventProducer;
        private readonly EventConsumer _consumer;
        private readonly IEventRepository _eventRepository;
        public EventWriterService(IEventProducer eventProducer, EventConsumer consumer, IEventRepository eventRepository)
        {
            _eventProducer = eventProducer;
            _consumer = consumer;
            _eventRepository = eventRepository;
        }
        public async Task<bool> CreateEvent(CreateEventDto dto, CancellationToken cancellation)
        {
            var @event = new EventBuilder()
                .WithTitle(dto.title)
                .WithDescription(dto.description)
                .WithOrganizer(dto.organizer)
                .WithEventDate(dto.eventDate)
                .WithLink(dto.link)
                .Build();

            await _eventRepository.CreateEvents(@event);


            var eventMessage = new EventDto
            {
                eventId = @event.EventId,
                categories = dto.categoriesId.ToList() // Добавляем категории сюда
            };

            await _eventProducer.ProduceEventDataAsync(eventMessage);

            var ready = await _consumer.CreateTopic(cancellation);

            if (ready == false)
            {
                await DeleteEvent(@event.EventId, cancellation);
            }

            return true;
        }

        public async Task<bool> DeleteEvent(string eventId, CancellationToken cancellation)
        {
            await _eventProducer.ProduceDeleteIntermediateAsync(eventId, cancellation);

            await _consumer.WaitNotificationForEventWasDeleted(cancellation);

            await _eventRepository.DeleteEvents(eventId);

            return true;
        }
    }
}
