using Domain.Annotations;
using Domain.Entities;

using HotChocolate;

using NetTopologySuite.Geometries;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    [GraphQLDescription("Representa uma localidade específica de uma empresa")]
    public class EstabelecimentoDTO
    {
        public EmpresaDTO? Empresa { get; set; }
        public string? Cnpj { get; set; }
        public int IdentificadorMatrizFilial { get; set; }
        public string? NomeFantasia { get; set; }
        public string? SituacaoCadastral { get; set; }
        public DateTime? DataSituacaoCadastral { get; set; }
        public MotivoSituacaoCadastralDTO? MotivoSituacaoCadastral { get; set; }
        public string? NomeDaCidadeNoExterior { get; set; }
        public DateTime? DataInicioAtividade { get; set; }
        public CnaeDTO? CnaeFiscalPrincipal { get; set; }
        public List<CnaeDTO> CnaesFiscaisSecundarios { get; set; } = new();
        public EnderecoDTO? Endereco { get; set; }
        public string? DDD1 { get; set; }
        public string? Telefone1 { get; set; }
        public string? DDD2 { get; set; }
        public string? Telefone2 { get; set; }
        public string? DDDDoFax { get; set; }
        public string? Fax { get; set; }
        public string? CorreioEletronico { get; set; }
        public string? SituacaoEspecial { get; set; }
        public DateTime? DataSituacaoEspecial { get; set; }
    }
}
