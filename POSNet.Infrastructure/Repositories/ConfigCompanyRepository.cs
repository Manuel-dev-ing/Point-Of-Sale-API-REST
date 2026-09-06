using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.EntityFrameworkCore;
using POSNet.Application.Interfaces;
using POSNet.Infrastructure.Persistence;
using POSNET.Domain.Entities;

namespace POSNet.Infrastructure.Repositories
{
    public class ConfigCompanyRepository : IConfigCompanyRepository
    {
        private readonly POSNetDbContext context;

        public ConfigCompanyRepository(POSNetDbContext context)
        {
            this.context = context;
        }

        public async Task<ConfiguracionEmpresa> GetConfiguracionEmpresa(int id)
        {

            var company = await context.ConfiguracionEmpresas.FirstOrDefaultAsync(x => x.Id == id);

            return company;
        }

        public async Task Add(ConfiguracionEmpresa configuracionEmpresa)
        {
            context.ConfiguracionEmpresas.Add(configuracionEmpresa);
        }


        public async Task<ConfiguracionEmpresa> GetFirstElement()
        {

            var company = await context.ConfiguracionEmpresas.FirstOrDefaultAsync();

            return company;
        }

        public async Task Update(ConfiguracionEmpresa configuracionEmpresa)
        {

            context.ConfiguracionEmpresas.Update(configuracionEmpresa);

        }
        
    }
}
