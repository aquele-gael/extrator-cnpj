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
    public interface ICnaeRepository
    {
        IEnumerable<Cnae> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao);
        IEnumerable<CnaeAggregate> ListarCnaesRaio(Point origem, double raio, List<string>? cnaes, bool? secundario);
        IEnumerable<CnaeAggregate> ListarCnaesPoligono(Polygon poligono, List<string>? cnaes, bool? secundario);
        IEnumerable<Cnae> GetAll();
    }
}
