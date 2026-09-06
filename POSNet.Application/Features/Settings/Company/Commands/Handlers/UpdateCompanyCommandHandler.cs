using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Settings.Company.Commands.Handlers
{
    public class UpdateCompanyCommandHandler : IRequestHandler<UpdateCompanyCommand>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IConfigCompanyRepository configCompanyRepository;

        public UpdateCompanyCommandHandler(IUnitOfWork unitOfWork, IConfigCompanyRepository configCompanyRepository)
        {
            this.unitOfWork = unitOfWork;
            this.configCompanyRepository = configCompanyRepository;
        }

        public async Task Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
        {

            var company = await configCompanyRepository.GetConfiguracionEmpresa(request.id);

            company.Id = request.id;
            company.NombreEmpresa = request.NombreEmpresa;
            company.Direccion = request.Direccion;
            company.Ciudad = request.Ciudad;
            company.Estado = request.Estado;
            company.CodigoPostal = request.CodigoPostal;
            company.Email = request.Email;
            company.Telefono = request.Telefono;
            company.SitioWeb = request.SitioWeb;

            await configCompanyRepository.Update(company);
            await unitOfWork.CommitAsymc();

        }

    }
}
