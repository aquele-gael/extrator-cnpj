using Domain.DataFilter;
using Domain.DataOrder;
using Domain.Entities;

using NetTopologySuite.Geometries;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IEstabelecimentoRepository
    {
        Task<IEnumerable<Estabelecimento>> Get(int Offset, int Limit, EstabelecimentoFilter? Filtro, EstabelecimentoOrder? Ordenacao);
    }
}