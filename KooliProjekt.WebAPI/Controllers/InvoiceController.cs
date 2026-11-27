using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Invoice;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InvoiceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<Invoice>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ListInvoicesQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Invoice>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetInvoiceQuery { Id = id }, cancellationToken);
            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}