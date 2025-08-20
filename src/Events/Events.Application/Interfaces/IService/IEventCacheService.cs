using Events.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Application.Interfaces.IService
{
    public interface IEventCacheService
    {
        Task<IEnumerable<GetEventDto>> GetCategoryFromCache(string? eventId, CancellationToken cancellation);

        Task RequestCategory(CancellationToken cancellation);
    }
}
