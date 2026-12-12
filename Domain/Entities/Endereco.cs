using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Annotations;

using NetTopologySuite.Geometries;

namespace Domain.Entities
{
    public class Endereco
    {
        public string? TipoDeLogradouro { get; set; }
        public string? Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        public string? Cep { get; set; }
        public string? Uf { get; set; }
        public string? NomeDaCidadeNoExterior { get; set; }
        public string? CodigoMunicipio { get; set; }
        public Municipio? Municipio { get; set; }
        public Point? Geolocation { get; set; }
        public double? Accuracy { get; set; }
        public DateTime? UltimaAlteracaoEndereco { get; set; }
    }
}
