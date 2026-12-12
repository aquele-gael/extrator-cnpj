using Domain.Annotations;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Socio
    {
        [PrimaryKey]
        public string CnpjBasico { get; set; } = "";
        public int IdentificadorSocio { get; set; }
        public string? NomeSocio { get; set; }
        [PrimaryKey]
        public string? CnpjCpfSocio { get; set; }
        public string? CodigoQualificacaoDeSocio { get; set; }
        [ParsingIgnored]
        public QualificacaoDeSocio? QualificacaoDeSocio { get; set; }
        public DateTime? DataEntradaSociedade { get; set; }
        public string? CodigoPais { get; set; }
        public string? CpfRepresentanteLegal { get; set; }
        public string? NomeRepresentanteLegal { get; set; }
        public string? CodigoQualificacaoDoRepresentanteLegal { get; set; }
        [ParsingIgnored]
        public QualificacaoDeSocio? QualificacaoDoRepresentanteLegal { get; set; }
        public int FaixaEtaria { get; set; }
    }
}
