using Application.Services.Interfaces;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repository;
using Domain.DataFilter;
using Domain.DataOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class QualificacaoDeSocioService : BaseService, IQualificacaoDeSocioService
    {
        private readonly IQualificacaoDeSocioRepository repository;

        public QualificacaoDeSocioService(MapperConfigProvider provider, IQualificacaoDeSocioRepository repository) : base(provider)
        {
            this.repository = repository;
        }

        public IEnumerable<QualificacaoDeSocioDTO> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            return mapper.Map<IEnumerable<QualificacaoDeSocio>, IEnumerable<QualificacaoDeSocioDTO>>(repository.Get(Offset, Limit, filtro, ordenacao));
        }

    }
}
