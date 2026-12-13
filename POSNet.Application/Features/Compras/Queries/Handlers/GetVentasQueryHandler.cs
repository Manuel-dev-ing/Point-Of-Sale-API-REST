using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.DTOs;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Compras.Queries.Handlers
{
    public class GetVentasQueryHandler : IRequestHandler<GetComprasQuery, IQueryable<CompraDTO>>
    {
        private readonly IComprasRepository comprasRepository;

        public GetVentasQueryHandler(IComprasRepository comprasRepository)
        {
            this.comprasRepository = comprasRepository;
        }

        public async Task<IQueryable<CompraDTO>> Handle(GetComprasQuery request, CancellationToken cancellationToken)
        {

            var compras = await comprasRepository.getPurchases();

            return compras;
        }


    }
}
