using HotChocolate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    [GraphQLDescription("Contém informações sobre participação da Empresa nos programas de Simples Nacional ou MEI")]
    public class SimplesMeiDTO
    {
        public EmpresaDTO? Empresa { get; set; }
        public string? OpcaoPeloSimples { get; set; }
        public DateTime? DataDeOpcaoPeloSimples { get; set; }
        public DateTime? DataDeExclusaoDoSimples { get; set; }
        public string? OpcaoPeloMei { get; set; }
        public DateTime? DataDeOpcaoPeloMei { get; set; }
        public DateTime? DataDeExclusaoDoMei { get; set; }
    }
}
