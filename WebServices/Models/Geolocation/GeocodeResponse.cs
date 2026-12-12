using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServices.Models.Geolocation
{
    public class GeocodeResponse
    {
        public string IdSolicitacao { get; set; } = "";
        public List<EnderecoResponse> Resultados { get; set; } = new();
    }
}
