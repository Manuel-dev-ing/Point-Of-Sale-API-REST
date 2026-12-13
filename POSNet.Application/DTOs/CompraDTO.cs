using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSNet.Application.DTOs
{
    public class CompraDTO
    {

        public int Id { get; set; }
        public string Usuario { get; set; }
        public string NumCompra { get; set; }
        public string Proveedor { get; set; }
        public DateOnly Fecha { get; set; }
        public int Productos { get; set; }
        public double Total { get; set; }
        public string Estado { get; set; }
        public IEnumerable<DetallesComprasDTO> DetallesCompras { get; set; }


    }
}
