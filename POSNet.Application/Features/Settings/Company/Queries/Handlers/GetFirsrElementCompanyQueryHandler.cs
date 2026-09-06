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
    public class GetFirsrElementCompanyQueryHandler : IRequestHandler<GetFirsrElementCompanyQuery, CompanyDTO?>
    {
        private readonly IConfigCompanyRepository configCompanyRepository;

        public GetFirsrElementCompanyQueryHandler(IConfigCompanyRepository configCompanyRepository)
        {
            this.configCompanyRepository = configCompanyRepository;
        }

        public async Task<CompanyDTO?> Handle(GetFirsrElementCompanyQuery request, CancellationToken cancellationToken)
        {

            var company = await configCompanyRepository.GetFirstElement();

            if (company != null)
            {
                var companyDTO = new CompanyDTO()
                {
                    Id = company.Id,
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


            return null;
        }
    }


}
