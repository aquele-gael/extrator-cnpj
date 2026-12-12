using HotChocolate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    [GraphQLDescription("Utilizado nas consultas por cerca geográfica, representando informações de quais Cnaes existem em uma determinada área, trazendo também a quantidade para cada Cnae específico")]
    public class CnaeAggregateDTO : CnaeDTO
    {
        public int Quantidade { get; set; }
    }
}
