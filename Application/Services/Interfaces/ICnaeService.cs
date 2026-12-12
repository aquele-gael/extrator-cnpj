using Domain.DTOs;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Requests;
using NetTopologySuite.Geometries;
using Domain.DataFilter;
using Domain.DataOrder;

namespace Application.Services.Interfaces
{
    public interface ICnaeService
    {
        IEnumerable<CnaeDTO> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao);
    }
}
