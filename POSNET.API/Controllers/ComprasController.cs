using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSNet.Application.Common.Extensions;
using POSNet.Application.DTOs;
using POSNet.Application.Features.Compras.Commands;
using POSNet.Application.Features.Compras.Queries;
using POSNet.Application.Features.Ventas.Queries;

namespace POSNET.API.Controllers
{
    
    [ApiController]
    [Route("api/compras")]
    public class ComprasController : ControllerBase
    {
        private readonly IMediator mediator;

        public ComprasController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<CompraDTO>> get([FromQuery] PaginacionDTO paginacionDTO)
        {
            var queryable = await mediator.Send(new GetComprasQuery());
            await HttpContext.InsertarParametrosPaginacionEnCabecera(queryable);
            var comras = await queryable.OrderBy(x => x.Id).Paginar(paginacionDTO).ToListAsync();

            return comras;
        }

        [HttpGet("totalCompras")]
        public async Task<int> totalCompras()
        {
            var total = await mediator.Send(new GetTotalComprasQuery());

            return total;
        }

        [HttpGet("totalPending")]
        public async Task<int> totalPending()
        {
            var total = await mediator.Send(new GetTotalPending());

            return total;
        }

        [HttpGet("totalSpend")]
        public async Task<decimal> totalSpend()
        {
            var total = await mediator.Send(new GetTotalSpend());

            return total;
        }



        [HttpPost]
        public async Task<ActionResult> post([FromBody] CreateCompraCommand command)
        {
            await mediator.Send(command);

            return Ok();
        }

        [HttpPost("pendienteCompra")]
        public async Task<ActionResult> pendienteCompra([FromBody] PendienteCompraCommand command)
        {

            await mediator.Send(command);

            return Ok();
        }

        [HttpPost("cancelCompra")]
        public async Task<ActionResult> cancelCompras([FromBody] CancelCompraCommand command)
        {

            await mediator.Send(command);

            return Ok();
        }

        [HttpPost("recibirCompras")]
        public async Task<ActionResult> recibirCompras([FromBody] RecibirCompraCommand command)
        {

            await mediator.Send(command);

            return Ok();
        }

     


    }
}
