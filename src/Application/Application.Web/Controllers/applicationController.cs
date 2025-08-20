using Application.Service.Commands;
using Application.Service.Queries;
using Application.Shared.Dto;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Application.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class applicationController : Controller
    {
        private readonly IMediator _mediator;
        public applicationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateApplication(CreateApplication command)
        {
            await _mediator.Send(command);

            return Ok(true);
        }

        [HttpGet]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> GetAllApplication()
        {
            var result = await _mediator.Send(new GetAllApplication());

            return Ok(result);
        }
    }
}
