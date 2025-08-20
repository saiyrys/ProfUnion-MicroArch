using Application.Shared.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Queries
{
    public record GetAllApplication() : IRequest<List<GetApplicationDto>>;
}
