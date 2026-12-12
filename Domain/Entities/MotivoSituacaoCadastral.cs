using Domain.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class MotivoSituacaoCadastral
    {
        public string Codigo { get; set; } = "";
        public string? Descricao { get; set; }
    }
}
