using Application.Services.Interfaces;
using Domain.DTOs;
using Application.Requests;
using Domain.DataFilter;
using Domain.DataOrder;

namespace API
{
    [GraphQLDescription("Endpoint para consultas de entidades e informações geográficas")]
    public class Query
    {
        private readonly ICnaeService cnaeService;
        private readonly IEmpresaService empresaService;
        private readonly IEstabelecimentoService estabelecimentoService;
        private readonly IMotivoSituacaoCadastralService motivoSituacaoCadastralService;
        private readonly INaturezaJuridicaService naturezaJuridicaService;
        private readonly IQualificacaoDeSocioService qualificacaoDeSocioService;
        private readonly ISocioService socioService;

        public Query(ICnaeService cnaeService, IEmpresaService empresaService, IEstabelecimentoService estabelecimentoService, IMotivoSituacaoCadastralService motivoSituacaoCadastralService, INaturezaJuridicaService naturezaJuridicaService, IQualificacaoDeSocioService qualificacaoDeSocioService, ISocioService socioService)
        {
            this.cnaeService = cnaeService;
            this.empresaService = empresaService;
            this.estabelecimentoService = estabelecimentoService;
            this.motivoSituacaoCadastralService = motivoSituacaoCadastralService;
            this.naturezaJuridicaService = naturezaJuridicaService;
            this.qualificacaoDeSocioService = qualificacaoDeSocioService;
            this.socioService = socioService;
        }

        [GraphQLDescription("Acesso aos CNAEs por diferentes opções de filtragem e ordenação")]
        public IEnumerable<CnaeDTO> Cnae(PagedRequest? paginacao, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            PagedRequest pag = paginacao ?? new PagedRequest(0, PagedRequest.MaxLimit);
            return cnaeService.Get(pag.Offset, pag.Limit, filtro, ordenacao);
        }

        
        [GraphQLDescription("Consulta uma Empresa com o Cnpj básico correspondente")]
        public EmpresaDTO? EmpresaByCnpjBasico([GraphQLDescription("O Cnpj Básico é definido pelos primeiros 8 dígitos do Cnpj completo e representa a empresa")] string cnpjBasico)
        {
            return empresaService.GetByCnpj(cnpjBasico);
        }

        [GraphQLDescription("Consulta um Socio com o Cnpj básico da empresa correspondente")]
        public IEnumerable<SocioDTO> SocioByCnpjBasico([GraphQLDescription("O Cnpj Básico é definido pelos primeiros 8 dígitos do Cnpj completo e representa a empresa")] string cnpjBasico)
        {
            return socioService.GetByCnpjEmpresa(cnpjBasico);
        }

        [GraphQLDescription("Acesso às naturezas jurídicas por diferentes opções de filtragem e ordenação")]
        public IEnumerable<NaturezaJuridicaDTO> NaturezaJuridica(PagedRequest? paginacao, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            PagedRequest pag = paginacao ?? new PagedRequest(0, PagedRequest.MaxLimit);
            return naturezaJuridicaService.Get(pag.Offset, pag.Limit, filtro, ordenacao);
        }

        [GraphQLDescription("Acesso aos motivos de situação cadastral por diferentes opções de filtragem e ordenação")]
        public IEnumerable<MotivoSituacaoCadastralDTO> MotivoSituacaoCadastral(PagedRequest? paginacao, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            PagedRequest pag = paginacao ?? new PagedRequest(0, PagedRequest.MaxLimit);
            return motivoSituacaoCadastralService.Get(pag.Offset, pag.Limit, filtro, ordenacao);
        }

        [GraphQLDescription("Acesso às qualificações de sócio por diferentes opções de filtragem e ordenação")]
        public IEnumerable<QualificacaoDeSocioDTO> QualificacaoDeSocio(PagedRequest? paginacao, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            PagedRequest pag = paginacao ?? new PagedRequest(0, PagedRequest.MaxLimit);
            return qualificacaoDeSocioService.Get(pag.Offset, pag.Limit, filtro, ordenacao);
        }

        [GraphQLDescription("Acesso aos estabelecimentos por diferentes opções de filtragem e ordenação")]
        public IEnumerable<EstabelecimentoDTO> Estabelecimento([GraphQLDescription("(Opcional) Paginação dos dados retornados pelo endpoint")] PagedRequest? paginacao, EstabelecimentoFilter? filtro, EstabelecimentoOrder? ordenacao)
        {
            paginacao ??= new PagedRequest(0, PagedRequest.MaxLimit);

            return estabelecimentoService.Get(paginacao.Offset, paginacao.Limit, filtro, ordenacao);
        }
    }
}