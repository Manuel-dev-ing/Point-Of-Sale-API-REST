using MediatR;
using Microsoft.AspNetCore.Mvc;
using POSNet.Application.DTOs;
using POSNet.Application.Features.Settings.Company.Commands;
using POSNet.Application.Features.Settings.Company.Queries;

namespace POSNET.API.Controllers
{


    [ApiController]
    [Route("api/configempresa")]
    public class ConfigEmpresaController : ControllerBase
    {
        private readonly IMediator mediator;

        public ConfigEmpresaController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("firstElement")]
        public async Task<ActionResult<CompanyDTO>> getElement()
        {
             /*
                si existe un id entonces hacer un where si no entonces un firstodefault
             */

            var company = await mediator.Send(new GetFirsrElementCompanyQuery());


            if (company == null)
            {
                return NotFound();
            }

            return company;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CompanyDTO>> getCompany(int id)
        {

            if (id <= 0)
            {
                return NotFound();
            }

            var company = await mediator.Send(new GetCompanyQuery(id));

            if (company == null)
            {
                return NotFound();
            }

            return company;
        }


        [HttpPost]
        public async Task<ActionResult> post([FromBody] CreateCompanyCommand createCompany)
        {

            var company = await mediator.Send(createCompany);


            return CreatedAtAction(nameof(getCompany), new {id = company.Id}, company);

        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> update(int id, [FromBody] UpdateCompanyCommand command)
        {

            if (id != command.id)
            {
                return NotFound("El id de la url no coincide con el id del cuerpo de la solicitud");
            }

            await mediator.Send(command);

            return NoContent();

        }


    }


}
