using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DataOrder
{
    public record SimpleEntityOrder (SimpleEntityOrder.SimpleField Campo, OrderType Tipo)
    {
        public enum SimpleField
        {
            Codigo,
            Descricao
        }
    }
}
