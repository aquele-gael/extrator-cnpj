using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using Domain.DTOs;
using Domain.Entities;

namespace Application
{
    public class MapperConfigProvider
    {
        private static MapperConfiguration? _config;

        public MapperConfiguration Config
        {
            get
            {
                if (_config == null)
                {
                    _config = Create();
                }

                return _config;
            }
        }

        private static MapperConfiguration Create()
        {
            return new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Cnae, CnaeDTO>();
                cfg.CreateMap<CnaeAggregate, CnaeAggregateDTO>();
                cfg.CreateMap<Empresa, EmpresaDTO>();
                cfg.CreateMap<Estabelecimento, EstabelecimentoDTO>();
                cfg.CreateMap<LastUpdated, LastUpdatedDTO>();
                cfg.CreateMap<MotivoSituacaoCadastral, MotivoSituacaoCadastralDTO>();
                cfg.CreateMap<Municipio, MunicipioDTO>();
                cfg.CreateMap<NaturezaJuridica, NaturezaJuridicaDTO>();
                cfg.CreateMap<QualificacaoDeSocio, QualificacaoDeSocioDTO>();
                cfg.CreateMap<SimplesMei, SimplesMeiDTO>();
                cfg.CreateMap<Socio, SocioDTO>();
                cfg.CreateMap<Endereco, EnderecoDTO>();
            });
        }
    }
}
