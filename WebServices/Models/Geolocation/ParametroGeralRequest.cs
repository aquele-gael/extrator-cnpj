using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServices.Models.Geolocation
{
    public class ParametroGeralRequest
    {
        public string Solucao { get; set; } = string.Empty;
        public List<ServicoGeocodeRequest> ServicosGeocode { get; set; } = new();
        public bool InserirCountry { get; set; } = false;
        public bool PermitirImprecisao { get; set; } = true;
    }
}
