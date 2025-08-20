using Application.Core.Models;
using Application.Core.Ports;
using Application.Infrastructure.CacheService;
using Application.Infrastructure.Messaging.Producer;
using Application.Service.Commands;
using Application.Shared.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Handler
{
    public class CreateApplicationCommandHandler : IRequestHandler<CreateApplication, CreateApplicationDto>
    {
        private readonly IRepository _repository;

        public CreateApplicationCommandHandler(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateApplicationDto> Handle(CreateApplication request, CancellationToken cancellationToken)
        {
            var application = new ApplicationModel
            {
                Id = Guid.NewGuid().ToString(),
                UserId = request.userId,
                EventId = request.eventId,
                Status = status_enum.PENDING
            };

            await _repository.CreateAsync(application, cancellationToken);

            return new CreateApplicationDto();
        }
    }
}
