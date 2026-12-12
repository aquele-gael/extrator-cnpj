using Domain.DTOs;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Requests;
using Domain.DataFilter;
using Domain.DataOrder;

namespace Application.Services.Interfaces
{
    public interface IEstabelecimentoService
    {
        IEnumerable<EstabelecimentoDTO> Get(int Offset, int Limit, EstabelecimentoFilter? Filtro, EstabelecimentoOrder? Ordenacao);
    }
}
