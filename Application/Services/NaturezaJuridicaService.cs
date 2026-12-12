using Application.Services.Interfaces;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DataFilter;
using Domain.DataOrder;

namespace Application.Services
{
    public class NaturezaJuridicaService : BaseService, INaturezaJuridicaService
    {
        private readonly INaturezaJuridicaRepository repository;

        public NaturezaJuridicaService(MapperConfigProvider provider, INaturezaJuridicaRepository repository) : base(provider)
        {
            this.repository = repository;
        }

        public IEnumerable<NaturezaJuridicaDTO> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            return mapper.Map<IEnumerable<NaturezaJuridica>, IEnumerable<NaturezaJuridicaDTO>>(repository.Get(Offset, Limit, filtro, ordenacao));
        }
    }
}
