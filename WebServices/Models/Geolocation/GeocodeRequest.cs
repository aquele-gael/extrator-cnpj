using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServices.Models.Geolocation
{
    public class GeocodeRequest
    {
        public List<EnderecoRequest> Enderecos { get; set; } = new();
        public ParametroGeralRequest ParametroGeralGeocode { get; set; } = new();
    }
}
