using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Compras.Commands.Handlers
{
    public class PendienteCompraCommandHandler : IRequestHandler<PendienteCompraCommand>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IComprasRepository comprasRepository;

        public PendienteCompraCommandHandler(IUnitOfWork unitOfWork, IComprasRepository comprasRepository)
        {
            this.unitOfWork = unitOfWork;
            this.comprasRepository = comprasRepository;
        }
        public async Task Handle(PendienteCompraCommand request, CancellationToken cancellationToken)
        {
            await comprasRepository.pendienteCompra(request.id);
            await unitOfWork.CommitAsymc();
        }
    }
}
