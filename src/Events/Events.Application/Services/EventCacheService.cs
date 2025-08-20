using Events.Application.Interfaces.IService;
using Events.Domain.Interface;
using Events.Domain.Interfaces;
using Events.Infrastructure.Data.Repositories;
using Events.Shared.Dto;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Application.Services
{
    public class EventCacheService : IEventCacheService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IEventCache _cache;
        private readonly IEventProducer _eventProducer;
        private readonly ILogger<EventService> _logger;

        public EventCacheService(IEventRepository eventRepository, IEventCache cache, ILogger<EventService> logger, IEventProducer eventProducer)
        {
            _eventRepository = eventRepository;
            _cache = cache;
            _logger = logger;
            _eventProducer = eventProducer;
        }

        public async Task<IEnumerable<GetEventDto>> GetCategoryFromCache(string? eventId, CancellationToken cancellation)
        {
            try
            {
                await RequestCategory(cancellation);

                var events = await _eventRepository.GetEvents();

                if (events == null || !events.Any())
                {
                    return new List<GetEventDto>();
                }

                var eventCategory = _cache.GetDataCache();

                if (!eventCategory.Any())
                    return new List<GetEventDto>((IEnumerable<GetEventDto>)events);

                var eventDtos = events.Select(e =>
                {
                    var categories = eventCategory.ContainsKey(e.EventId)
                            ? eventCategory[e.EventId]
                            : new List<string>();

                    return new GetEventDto
                    {
                        eventId = e.EventId,
                        title = e.Title,
                        organizer = e.Organizer,
                        description = e.Description,
                        eventDate = e.EventDate.ToShortDateString(),
                        link = e.Link,
                        createdAt = e.CreatedAt.ToShortDateString(),
                        updatedAt = e.UpdatedAt.ToShortDateString(),
                        categories = (ICollection<string>)categories
                    };
                }).ToList();

                return eventDtos;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Неизвестная ошибка при получении событий");
                return new List<GetEventDto>();
            }
            
        }

        public async Task RequestCategory(CancellationToken cancellation)
        {
            await _eventProducer.RequestAllCategories(cancellation);

            await _cache.WaitForCacheUpdateAsync(cancellation);
        }
    }
}
