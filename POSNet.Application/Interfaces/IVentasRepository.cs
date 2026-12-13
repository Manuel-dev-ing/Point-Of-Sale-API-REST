using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POSNet.Application.DTOs;
using POSNET.Domain.Entities;

namespace POSNet.Application.Interfaces
{
    public interface IVentasRepository
    {
        Task createVenta(Venta venta);
        Task<IQueryable<SalesDTO>> getSales();
        Task<decimal> getTotalRevenue();
        Task<int> getTotalVentas();
    }
}
