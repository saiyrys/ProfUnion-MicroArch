using Events.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Application.Interfaces.IService
{
    public interface IEventReaderService
    {
        Task<(IEnumerable<GetEventDto>, int TotalPages)> GetEvents(int page, CancellationToken cancellation, QueryDto query, SortState sort);

        Task<GetEventDto> GetEventById(string eventId, CancellationToken cancellation);
    }
}
