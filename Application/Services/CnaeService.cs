using Application.Services.Interfaces;
using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Requests;
using NetTopologySuite.Geometries;
using Domain.DataFilter;
using Domain.DataOrder;

namespace Application.Services
{
    public class CnaeService : BaseService, ICnaeService
    {
        private readonly ICnaeRepository repository;

        public CnaeService(ICnaeRepository repository, MapperConfigProvider provider) : base(provider)
        {
            this.repository = repository;
        }

        public IEnumerable<CnaeDTO> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            return mapper.Map<IEnumerable<Cnae>, IEnumerable<CnaeDTO>>(repository.Get(Offset, Limit, filtro, ordenacao));
        }
    }
}
