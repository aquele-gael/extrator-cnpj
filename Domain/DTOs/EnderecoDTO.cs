using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotChocolate;
using NetTopologySuite.Geometries;

namespace Domain.DTOs
{
    public class EnderecoDTO
    {
        public string? TipoDeLogradouro { get; set; }
        public string? Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        public string? Cep { get; set; }
        public string? Uf { get; set; }
        public string? NomeDaCidadeNoExterior { get; set; }
        public MunicipioDTO? Municipio { get; set; }
        [GraphQLIgnore]
        public Point? Geolocation { get; set; }
        public CoordenadaDTO? GeoLocalizacao
        {
            get
            {
                return Geolocation != null ? CoordenadaDTO.FromCoordinate(Geolocation.Coordinate) : null;
            }
        }
    }
}
