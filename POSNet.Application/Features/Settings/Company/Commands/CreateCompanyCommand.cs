using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using POSNet.Application.DTOs;

namespace POSNet.Application.Features.Settings.Company.Commands
{
    public record CreateCompanyCommand(string NombreEmpresa, string Direccion, string Ciudad, string Estado, string CodigoPostal, string Email, string Telefono, string SitioWeb) : IRequest<CompanyDTO>;
    
}
