using Domain.DataFilter;
using Domain.DataOrder;
using Domain.DTOs;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface ISocioService
    {
        IEnumerable<SocioDTO> GetByCnpjEmpresa(string Cnpj);
    }
}
