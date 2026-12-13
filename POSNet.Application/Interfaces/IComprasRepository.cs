using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POSNet.Application.DTOs;
using POSNET.Domain.Entities;

namespace POSNet.Application.Interfaces
{
    public interface IComprasRepository
    {
        Task cancelarCompra(int id);
        Task createCompra(Compra compra);
        Task<IQueryable<CompraDTO>> getPurchases();
        Task<int> getTotalCompras();
        Task<int> getTotalPending();
        Task<decimal> getTotalSpend();
        Task pendienteCompra(int id);
        Task recibirOrdenCompra(int id);
    }
}
