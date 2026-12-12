using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServices.Models.Geolocation
{
    public class ServicoGeocodeRequest
    {
        public string Servico { get; set; } = "";
        public int OrdemPreferencial { get; set; }
    }
}
