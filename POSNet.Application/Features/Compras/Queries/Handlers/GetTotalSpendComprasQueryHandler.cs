using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Compras.Queries.Handlers
{
    public class GetTotalSpendComprasQueryHandler : IRequestHandler<GetTotalSpend, decimal>
    {
        private readonly IComprasRepository comprasRepository;

        public GetTotalSpendComprasQueryHandler(IComprasRepository comprasRepository)
        {
            this.comprasRepository = comprasRepository;
        }

        public async Task<decimal> Handle(GetTotalSpend request, CancellationToken cancellationToken)
        {
            var spend = await comprasRepository.getTotalSpend();

            return spend;

        }


    }



}
