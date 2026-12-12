using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class SocioDTO
    {
        public EmpresaDTO? Empresa { get; set; }
        public int IdentificadorSocio { get; set; }
        public string? NomeSocio { get; set; }
        public string? CnpjCpfSocio { get; set; }
        public QualificacaoDeSocioDTO? QualificacaoDeSocio { get; set; }
        public DateTime? DataEntradaSociedade { get; set; }
        public string? CpfRepresentanteLegal { get; set; }
        public string? NomeRepresentanteLegal { get; set; }
        public QualificacaoDeSocioDTO? QualificacaoDoRepresentanteLegal { get; set; }
        public int FaixaEtaria { get; set; }
        public string DescricaoFaixaEtaria
        {
            get
            {
                return FaixaEtaria < DescricoesFaixaEtaria.Length ? DescricoesFaixaEtaria[FaixaEtaria] : DescricoesFaixaEtaria[0];
            }
        }

        private static readonly string[] DescricoesFaixaEtaria = new string[]
        {
            "Não se aplica",
            "Entre 0 a 12 anos",
            "Entre 13 a 20 anos",
            "Entre 21 a 30 anos",
            "Entre 31 a 40 anos",
            "Entre 41 a 50 anos",
            "Entre 51 a 60 anos",
            "Entre 61 a 70 anos",
            "Entre 71 a 80 anos",
            "Maiores de 80 anos"
        };
    }
}
