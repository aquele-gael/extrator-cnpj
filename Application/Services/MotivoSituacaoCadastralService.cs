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
    public class MotivoSituacaoCadastralService : BaseService, IMotivoSituacaoCadastralService
    {
        private readonly IMotivoSituacaoCadastralRepository repository;

        public MotivoSituacaoCadastralService(MapperConfigProvider provider, IMotivoSituacaoCadastralRepository repository) : base(provider)
        {
            this.repository = repository;
        }

        public IEnumerable<MotivoSituacaoCadastralDTO> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            return mapper.Map<IEnumerable<MotivoSituacaoCadastral>, IEnumerable<MotivoSituacaoCadastralDTO>>(repository.Get(Offset, Limit, filtro, ordenacao));
        }
    }
}
