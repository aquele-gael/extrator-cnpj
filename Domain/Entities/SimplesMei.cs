using Domain.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SimplesMei
    {
        [PrimaryKey]
        public string CnpjBasico { get; set; } = "";
        [ParsingIgnored]
        public Empresa? Empresa { get; set; }
        public string? OpcaoPeloSimples { get; set; }
        public DateTime? DataDeOpcaoPeloSimples { get; set; }
        public DateTime? DataDeExclusaoDoSimples { get; set; }
        public string? OpcaoPeloMei { get; set; }
        public DateTime? DataDeOpcaoPeloMei { get; set; }
        public DateTime? DataDeExclusaoDoMei { get; set; }
    }
}
