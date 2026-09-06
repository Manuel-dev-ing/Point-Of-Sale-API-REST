using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.DTOs;
using POSNet.Application.Interfaces;

namespace POSNet.Application.Features.Settings.Company.Queries.Handlers
{
    public class GetCompanyQueryHandler : IRequestHandler<GetCompanyQuery, CompanyDTO>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IConfigCompanyRepository configCompanyRepository;

        public GetCompanyQueryHandler(IUnitOfWork unitOfWork, IConfigCompanyRepository configCompanyRepository)
        {
            this.unitOfWork = unitOfWork;
            this.configCompanyRepository = configCompanyRepository;
        }
        public async Task<CompanyDTO> Handle(GetCompanyQuery request, CancellationToken cancellationToken)
        {

            var company = await configCompanyRepository.GetConfiguracionEmpresa(request.id);

            var companyDTO = new CompanyDTO()
            {
                NombreEmpresa = company.NombreEmpresa,
                Direccion = company.Direccion,
                Ciudad = company.Ciudad,
                Estado = company.Estado,
                CodigoPostal = company.CodigoPostal,
                Email = company.Email,
                Telefono = company.Telefono,
                SitioWeb = company.SitioWeb
            };

            return companyDTO;

        }
    }
}
