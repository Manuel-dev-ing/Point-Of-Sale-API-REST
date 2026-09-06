using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSNet.Application.DTOs
{
    public class CompanyDTO
    {

        public int Id { get; set; }

        public string NombreEmpresa { get; set; }

        public string Direccion { get; set; }

        public string Ciudad { get; set; }

        public string Estado { get; set; }

        public string CodigoPostal { get; set; }

        public string Email { get; set; }

        public string Telefono { get; set; }

        public string SitioWeb { get; set; }


    }
}
