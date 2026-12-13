using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using POSNet.Application.DTOs;
using POSNet.Application.Interfaces;
using POSNet.Infrastructure.Persistence;
using POSNET.Domain.Entities;

namespace POSNet.Infrastructure.Repositories
{
    public class VentasRepository : IVentasRepository
    {
        private readonly POSNetDbContext context;

        public VentasRepository(POSNetDbContext context)
        {
            this.context = context;
        }

        public async Task<IQueryable<SalesDTO>> getSales()
        {

            var salesDTO = context.Ventas
                                .Include(x => x.IdClienteNavigation)
                                .Include(x => x.DetalleVenta)
                                .Select(x => new SalesDTO()
                                {
                                    Id = x.Id,
                                    Folio = x.NumeroVenta,
                                    Fecha = (DateOnly)x.Fecha,
                                    Cliente = x.IdClienteNavigation.Nombre + " " + x.IdClienteNavigation.PrimerApellido,
                                    Productos = x.DetalleVenta.Select(x => x.Cantidad).Count(),
                                    Total = (decimal)x.Total,
                                    DetalleVenta = x.DetalleVenta.Select(a => new DetailsSalesDTO()
                                    {
                                        Producto = a.IdProductoNavigation.Nombre,
                                        Cantidad = (int)a.Cantidad,
                                        Precio = (decimal)a.Precio,
                                        Total = (decimal)a.Total


                                    }).ToList()

                                }).AsQueryable(); 
            return salesDTO;

        }

        public async Task<decimal> getTotalRevenue()
        {
            var total = context.Ventas.Sum(x => x.Total);

            return (decimal)total;
        }

        public async Task<int> getTotalVentas()
        {
            var total = context.Ventas.Count();

            return total;
        }

        public async Task createVenta(Venta venta)
        {

            context.Ventas.Add(venta);

        }

       

    }
}
