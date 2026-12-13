using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Compras.Queries.Handlers
{
    public class GetTotalPendingComprasQueryHandler : IRequestHandler<GetTotalPending, int>
    {
        private readonly IComprasRepository comprasRepository;

        public GetTotalPendingComprasQueryHandler(IComprasRepository comprasRepository)
        {
            this.comprasRepository = comprasRepository;
        }


        public async Task<int> Handle(GetTotalPending request, CancellationToken cancellationToken)
        {

            var total_pending = await comprasRepository.getTotalPending();

            return total_pending;
        }


    }
}
