using Domain.DTOs;
using Domain.DataFilter;
using Domain.DataOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface IMotivoSituacaoCadastralService
    {
        IEnumerable<MotivoSituacaoCadastralDTO> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao);
    }
}
