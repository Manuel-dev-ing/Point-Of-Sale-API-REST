using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POSNET.Domain.Entities;

namespace POSNet.Application.Interfaces
{
    public interface IConfigCompanyRepository
    {

        Task Add(ConfiguracionEmpresa configuracionEmpresa);
        Task<ConfiguracionEmpresa> GetConfiguracionEmpresa(int id);
        Task<ConfiguracionEmpresa> GetFirstElement();
        Task Update(ConfiguracionEmpresa configuracionEmpresa);
    }
}
