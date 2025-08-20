using Application.Core.Ports;
using Application.Infrastructure.Messaging.Producer;
using Application.Service.Queries;
using Application.Shared.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Handler
{
    public class GetAllApplicationQueryHandler : IRequestHandler<GetAllApplication, List<GetApplicationDto>>
    {
        private readonly IService _service;

        public GetAllApplicationQueryHandler(IService service)
        {
            _service = service;
        }
        
        public async Task<List<GetApplicationDto>> Handle(GetAllApplication request, CancellationToken cancellationToken)
        {
            return await _service.GetForApplicationData(cancellationToken);
        }
    }
}
