using Domain.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Empresa
    {
        [PrimaryKey]
        public string CnpjBasico { get; set; } = "";
        public string? RazaoSocial { get; set; }
        [ParsingIgnored]
        public List<Socio> Socios { get; set; } = new();
        public string? CodigoNaturezaJuridica { get; set; }
        [ParsingIgnored]
        public NaturezaJuridica? NaturezaJuridica { get; set; }
        public string? CodigoQualificacaoResponsavel { get; set; }
        [ParsingIgnored]
        public QualificacaoDeSocio? QualificacaoResponsavel { get; set; }
        [ParsingIgnored]
        public SimplesMei? InfoSimplesNacionalMei { get; set; }
        public double CapitalSocial { get; set; }
        public string? Porte { get; set; }
        public string? EnteFederativo { get; set; }
    }
}
