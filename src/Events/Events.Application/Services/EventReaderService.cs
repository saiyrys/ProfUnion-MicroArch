using Events.Application.Interfaces;
using Events.Application.Interfaces.IService;
using Events.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Application.Services
{
    public class EventReaderService : IEventReaderService
    {
        private readonly IEventCacheService _eventCacheService;
        private readonly ISearch _search;
        private readonly ISortAction _sortAction;
        private readonly IPagination _pagination;

        public EventReaderService(IEventCacheService eventCacheService, ISearch search, ISortAction sortAction, IPagination pagination)
        {
            _eventCacheService = eventCacheService;
            _search = search;
            _sortAction = sortAction;
            _pagination = pagination;
        }

        public async Task<(IEnumerable<GetEventDto>, int TotalPages)> GetEvents(int page, CancellationToken cancellation, QueryDto query, SortState sort)
        {
            var eventDto = await _eventCacheService.GetCategoryFromCache(null, cancellation);

            if (eventDto == null || !eventDto.Any())
            {
                return (new List<GetEventDto>(), 0);
            }

            if (!string.IsNullOrEmpty(query.search))
            {
                eventDto = await _search.SearchingEvents(eventDto, query);
            }

            if (sort != SortState.Current)
            {
                eventDto = _sortAction.SortObject(eventDto, sort);
            }

            var paginationItem = await _pagination.Paginate(eventDto.ToList(), page);

            eventDto = paginationItem.Items;
            int totalPages = paginationItem.TotalPages;

            return (eventDto, totalPages);
        }

        public async Task<GetEventDto> GetEventById(string eventId, CancellationToken cancellation)
        {
            var eventDto = await _eventCacheService.GetCategoryFromCache(eventId, cancellation);

            var @event = eventDto.FirstOrDefault(e => e.eventId == eventId);

            return @event;
        }

    }
}
