using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Compras.Queries.Handlers
{
    public class GetTotalComprasQueryHandler : IRequestHandler<GetTotalComprasQuery, int>
    {
        private readonly IComprasRepository comprasRepository;

        public GetTotalComprasQueryHandler(IComprasRepository comprasRepository)
        {
            this.comprasRepository = comprasRepository;
        }


        public async Task<int> Handle(GetTotalComprasQuery request, CancellationToken cancellationToken)
        {

            var total = await comprasRepository.getTotalCompras();

            return total;
        }
    }
}
