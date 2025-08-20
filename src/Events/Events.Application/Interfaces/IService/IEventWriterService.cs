using Events.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Application.Interfaces.IService
{
    public interface IEventWriterService
    {
        Task<bool> CreateEvent(CreateEventDto dto, CancellationToken cancellation);

        Task<bool> DeleteEvent(string eventId, CancellationToken cancellation);
    }
}
