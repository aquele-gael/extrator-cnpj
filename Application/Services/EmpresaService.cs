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
    public class EmpresaService : BaseService, IEmpresaService
    {
        private readonly IEmpresaRepository repository;

        public EmpresaService(MapperConfigProvider provider, IEmpresaRepository repository) : base(provider)
        {
            this.repository = repository;
        }

        public EmpresaDTO? GetByCnpj(string Cnpj)
        {
            return mapper.Map<Empresa?, EmpresaDTO?>(repository.GetByCnpjBasico(Cnpj).Result);
        }
    }
}
