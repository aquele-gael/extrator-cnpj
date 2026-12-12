using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotChocolate;

namespace Domain.DataOrder
{
    [GraphQLDescription("Opções de ordenação para o retorno dos dados de estabelecimento")]
    public record EstabelecimentoOrder (EstabelecimentoOrder.EstabelecimentoField Campo, [GraphQLDescription("Tipo de ordenação ASC/DESC")] OrderType Tipo)
    {
        [GraphQLDescription("Campos disponíveis para ordenação dos resultados")]
        public enum EstabelecimentoField
        {
            Cnpj,
            CnpjBasico,
            NomeFantasia,
        }
    }
}
