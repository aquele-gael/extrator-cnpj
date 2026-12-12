using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class EmpresaDTO
    {
        public string CnpjBasico { get; set; } = "";
        public string? RazaoSocial { get; set; }
        public NaturezaJuridicaDTO? NaturezaJuridica { get; set; }
        public QualificacaoDeSocioDTO? QualificacaoResponsavel { get; set; }
        public SimplesMeiDTO? InfoSimplesNacionalMei { get; set; }
        public List<SocioDTO> Socios { get; set; } = new();
        public double CapitalSocial { get; set; }
        public string? Porte { get; set; }
        public string? EnteFederativo { get; set; }
    }
}
