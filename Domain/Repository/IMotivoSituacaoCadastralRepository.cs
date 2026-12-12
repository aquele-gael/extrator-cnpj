using Domain.Entities;
using Domain.DataFilter;
using Domain.DataOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IMotivoSituacaoCadastralRepository
    {
        IEnumerable<MotivoSituacaoCadastral> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao);
    }
}
