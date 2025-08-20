using Application.Shared.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Commands
{
    public record CreateApplication(long userId, string eventId) : IRequest<CreateApplicationDto>;
}
