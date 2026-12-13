using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Compras.Commands.Handlers
{
    public class RecibirCompraCommandHandler : IRequestHandler<RecibirCompraCommand>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IComprasRepository comprasRepository;

        public RecibirCompraCommandHandler(IUnitOfWork unitOfWork, IComprasRepository comprasRepository)
        {
            this.unitOfWork = unitOfWork;
            this.comprasRepository = comprasRepository;
        }


        public async Task Handle(RecibirCompraCommand request, CancellationToken cancellationToken)
        {

            await comprasRepository.recibirOrdenCompra(request.id);
            await unitOfWork.CommitAsymc();

        }


    }
}
