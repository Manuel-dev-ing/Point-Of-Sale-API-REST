using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Compras.Commands.Handlers
{
    public class CancelCompraCommandHandler : IRequestHandler<CancelCompraCommand>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IComprasRepository comprasRepository;

        public CancelCompraCommandHandler(IUnitOfWork unitOfWork, IComprasRepository comprasRepository)
        {
            this.unitOfWork = unitOfWork;
            this.comprasRepository = comprasRepository;
        }


        public async Task Handle(CancelCompraCommand request, CancellationToken cancellationToken)
        {
            await comprasRepository.cancelarCompra(request.id);

            await unitOfWork.CommitAsymc();

        }



    }
}
