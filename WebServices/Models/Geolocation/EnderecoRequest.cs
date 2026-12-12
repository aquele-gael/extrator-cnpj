using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServices.Models.Geolocation
{
    public class EnderecoRequest
    {
        public string CodigoIdentificador { get; set; } = "";
        public string? DescricaoIdentificador { get; set; }
        public string Cep { get; set; } = "";
        public string? Cidade { get; set; }
        public string? Bairro { get; set; }
        public string? Rua { get; set; }
        public string? Numero { get; set; }
        public string? Uf { get; set; }
        public string Pais { get; set; } = "";
        public string? Logradouro { get; set; }
        public string? TipoLogradouro { get; set; }
    }
}
