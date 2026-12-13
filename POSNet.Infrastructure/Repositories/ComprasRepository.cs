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
    public class ComprasRepository : IComprasRepository
    {
        private readonly POSNetDbContext context;

        public ComprasRepository(POSNetDbContext context)
        {
            this.context = context;
        }


        public async Task<IQueryable<CompraDTO>> getPurchases()
        {

            var purchase = context.Compras
                .Include(x => x.IdUsuarioNavigation)
                .Include(x => x.IdProveedorNavigation)
                .Include(x => x.IdEstadoNavigation)
                .Select(x => new CompraDTO()
                {
                    Id = x.Id,
                    NumCompra = x.NumeroCompra,
                    Proveedor = x.IdProveedorNavigation.Nombre + " " + x.IdProveedorNavigation.PrimerApellido,
                    Fecha = (DateOnly)x.Fecha,
                    Productos = x.DetalleCompras.Select(x => x.Cantidad).Count(),
                    Total = (double)x.Total,
                    Estado = x.IdEstadoNavigation.Nombre,
                    DetallesCompras = x.DetalleCompras.Select(x => new DetallesComprasDTO()
                    {
                        Id = x.Id,
                        Producto = x.IdProductoNavigation.Nombre,
                        Cantidad = (int)x.Cantidad,
                        Precio = (double)x.Precio,
                        Total = (double)x.Total

                    }).ToList()

                }).AsQueryable();

            return purchase;
        }

        public async Task<int> getTotalCompras()
        {
            var total = context.Compras.Count();

            return total;
        }

        public async Task<int> getTotalPending()
        {
            var total = context.Compras
                .Where(x => x.IdEstado == 3).Count();

            return total;
        }

        public async Task<decimal> getTotalSpend()
        {
            var total = context.Compras.Sum(x => x.Total);

            return (decimal)total;
        }



        public async Task createCompra(Compra compra)
        {

            context.Compras.Add(compra);
        }

        public async Task pendienteCompra(int id)
        {
            // validar si el id existe
            var compra = await context.Compras.Where(x => x.Id == id).FirstOrDefaultAsync();
            compra.IdEstado = 3;

            context.Compras.Update(compra);

        }

        public async Task cancelarCompra(int id)
        {
            // validar si el id existe
            var compra = await context.Compras.Where(x => x.Id == id).FirstOrDefaultAsync();
            compra.IdEstado = 2;

            context.Compras.Update(compra);
           
        }

        public async Task recibirOrdenCompra(int id)
        {

            var compra = await context.Compras.Where(x => x.Id == id).FirstOrDefaultAsync();
            compra.IdEstado = 1;

            context.Compras.Update(compra);

        }


    }
}
