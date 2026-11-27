using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Renting;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RentingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RentingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<Renting>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ListRentingsQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Renting>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetRentingQuery { Id = id }, cancellationToken);
            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}