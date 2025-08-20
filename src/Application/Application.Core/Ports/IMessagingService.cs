using Application.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.Ports
{
    public interface IMessagingService
    {
        Task<List<GetApplicationDto>> GetForApplicationData(CancellationToken cancellation);
    }
}
