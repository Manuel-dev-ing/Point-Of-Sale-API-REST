using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using POSNet.Application.DTOs;
using POSNet.Application.Interfaces;
using POSNET.Domain.Entities;

namespace POSNet.Application.Features.Settings.Company.Commands.Handlers
{
    public class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, CompanyDTO>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IConfigCompanyRepository configCompanyRepository;

        public CreateCompanyCommandHandler(IUnitOfWork unitOfWork, IConfigCompanyRepository configCompanyRepository)
        {
            this.unitOfWork = unitOfWork;
            this.configCompanyRepository = configCompanyRepository;
        }

        public async Task<CompanyDTO> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
        {

            var company = new ConfiguracionEmpresa()
            {
                NombreEmpresa = request.NombreEmpresa,
                Direccion = request.Direccion,
                Ciudad = request.Ciudad,
                Estado = request.Estado,
                CodigoPostal = request.CodigoPostal,
                Email = request.Email,
                Telefono = request.Telefono,
                SitioWeb = request.SitioWeb
            };

            await configCompanyRepository.Add(company);
            await unitOfWork.CommitAsymc();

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
    }
}
