using Application.Services.Interfaces;

using Domain.DTOs;
using Domain.Entities;
using Domain.Repository;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class SocioService : BaseService, ISocioService
    {
        private readonly ISocioRepository repository;

        public SocioService(MapperConfigProvider provider, ISocioRepository repository) : base(provider)
        {
            this.repository = repository;
        }

        public IEnumerable<SocioDTO> GetByCnpjEmpresa(string Cnpj)
        {
            return mapper.Map<IEnumerable<Socio>, IEnumerable<SocioDTO>>(repository.GetByCnpjEmpresa(Cnpj));
        }
    }
}
