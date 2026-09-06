using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace POSNet.Application.Features.Settings.Company.Commands
{
    public record UpdateCompanyCommand(int id, string NombreEmpresa, string Direccion, string Ciudad, string Estado, string CodigoPostal, string Email, string Telefono, string SitioWeb) : IRequest
    {
    }
}
