using Application.Services.Interfaces;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repository;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Requests;
using Domain.DataFilter;
using Domain.DataOrder;

namespace Application.Services
{
    public class EstabelecimentoService : BaseService, IEstabelecimentoService
    {
        private readonly IEstabelecimentoRepository repository;

        public EstabelecimentoService(MapperConfigProvider provider, IEstabelecimentoRepository repository) : base(provider)
        {
            this.repository = repository;
        }

        public IEnumerable<EstabelecimentoDTO> Get(int Offset, int Limit, EstabelecimentoFilter? Filtro, EstabelecimentoOrder? Ordenacao)
        {
            return mapper.Map<IEnumerable<Estabelecimento>, IEnumerable<EstabelecimentoDTO>>(repository.Get(Offset, Limit, Filtro, Ordenacao).Result);
        }
    }
}