using Domain.DataFilter;
using Domain.DataOrder;
using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface ISocioRepository
    {
        IEnumerable<Socio> GetByCnpjEmpresa(string Cnpj);
    }
}
