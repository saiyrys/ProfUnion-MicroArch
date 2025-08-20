using Events.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Application.Interfaces.IService
{
    public interface IEventService
    {
        Task<(IEnumerable<GetEventDto>, int TotalPages)> GetEvents(int page, CancellationToken cancellation, QueryDto query, SortState sort);
        /*        Task<ICollection<GetEventDto>> GetEventsWithCategory();*/
        Task<GetEventDto> GetEventById(string eventId, CancellationToken cancellation);
        /*        Task<bool> confirmLink(string eventId);*/
        Task<bool> CreateEvent(CreateEventDto eventsCreate, CancellationToken cancellation);
        /*        Task<bool> UpdateEvents(string eventId, UpdateEventDto updateEvent);*/
        Task<bool> DeleteEvent(string eventId, CancellationToken cancellation);
    }
}
