using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServices.Models.Geolocation
{
    public class EnderecoResponse
    {
        public string CodigoIdentificador { get; set; } = "";
        public string? DescricaoIdentificador { get; set; }
        public LocalizacaoResponse Localizacao { get; set; } = new();
    }
}
