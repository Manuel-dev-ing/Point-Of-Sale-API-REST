using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure;

namespace POSNet.Application.DTOs
{
    public class SalesDTO
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public DateOnly Fecha { get; set; }
        public string Cliente { get; set; }
        public int Productos { get; set; }
        public decimal Total { get; set; }
        public IEnumerable<DetailsSalesDTO> DetalleVenta { get; set; }


    }
}
