using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.DTOs;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Ventas.Queries.Handlers
{
    public class GetVentasQueryHandler : IRequestHandler<GetVentasQuery, IQueryable<SalesDTO>>
    {
        private readonly IVentasRepository ventasRepository;

        public GetVentasQueryHandler(IVentasRepository ventasRepository)
        {
            this.ventasRepository = ventasRepository;
        }

        public async Task<IQueryable<SalesDTO>> Handle(GetVentasQuery request, CancellationToken cancellationToken)
        {

            var salesDTO = await ventasRepository.getSales();

            return salesDTO;

        }
    }
}
