using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotChocolate;

namespace Domain.DataOrder
{
    [GraphQLDescription("Representa se os dados devem ser ordenados na ordem crescente ou decrescente de acordo com o campo especificado")]
    public enum OrderType
    {
        Ascending,
        Descending,
    }
}
