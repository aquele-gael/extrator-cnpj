using Domain.Annotations;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Estabelecimento
    {
        [PrimaryKey]
        public string CnpjBasico { get; set; } = "";
        [PrimaryKey]
        public string? CnpjOrdem { get; set; }
        [PrimaryKey]
        public string? CnpjDigitoVerificador { get; set; }
        [ParsingIgnored]
        public string Cnpj { get { return $"{CnpjBasico}{CnpjOrdem}{CnpjDigitoVerificador}"; } }
        [ParsingIgnored]
        public Empresa? Empresa { get; set; }
        public int IdentificadorMatrizFilial { get; set; }
        public string? NomeFantasia { get; set; }
        public string? SituacaoCadastral { get; set; }
        public DateTime? DataSituacaoCadastral { get; set; }
        public string? CodigoMotivoSituacaoCadastral { get; set; }
        [ParsingIgnored]
        public MotivoSituacaoCadastral? MotivoSituacaoCadastral { get; set; }
        public string? NomeDaCidadeNoExterior { get; set; }
        public string? CodigoPais { get; set; }
        public DateTime? DataInicioAtividade { get; set; }
        public string? CodigoCnaeFiscalPrincipal { get; set; }
        [ParsingIgnored]
        public Cnae? CnaeFiscalPrincipal { get; set; }
        public string? CnaeFiscalSecundaria { get; set; }
        [ParsingIgnored]
        public List<Cnae> CnaesFiscaisSecundarios { get; set; } = new();
        public string? TipoDeLogradouro { get; set; }
        public string? Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        public string? Cep { get; set; }
        public string? Uf { get; set; }
        public string? CodigoMunicipio { get; set; }
        [ParsingIgnored]
        public Endereco? Endereco { get; set; }
        public string? DDD1 { get; set; }
        public string? Telefone1 { get; set; }
        public string? DDD2 { get; set; }
        public string? Telefone2 { get; set; }
        public string? DDDDoFax { get; set; }
        public string? Fax { get; set; }
        public string? CorreioEletronico { get; set; }
        public string? SituacaoEspecial { get; set; }
        public DateTime? DataSituacaoEspecial { get; set; }
        [ParsingIgnored]
        public Point? Geolocation { get; set; }
        [ParsingIgnored]
        public double? Accuracy { get; set; }
        [ParsingIgnored]
        public DateTime? UltimaAlteracaoEndereco { get; set; }
    }
}
