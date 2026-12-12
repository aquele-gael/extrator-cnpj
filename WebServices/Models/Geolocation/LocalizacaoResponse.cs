using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServices.Models.Geolocation
{
    public class LocalizacaoResponse
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Cidade { get; set; }
        public string? Bairro { get; set; }
        public string? Rua { get; set; }
        public string? Numero { get; set; }
        public string? Uf { get; set; }
        public string? EnderecoFormatado { get; set; }
        public bool EnderecoImpreciso { get; set; } = false;
        public double Confianca { get; set; } = 1.0;
        public double Raio { get; set; } = 0.0;
    }
}
