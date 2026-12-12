using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotChocolate;

using NetTopologySuite.Geometries;

namespace Domain.DTOs
{
    public class CoordenadaDTO
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [GraphQLIgnore]
        public bool Equals(CoordenadaDTO vertice)
        {
            return Latitude == vertice.Latitude && Longitude == vertice.Longitude;
        }

        public static CoordenadaDTO FromCoordinate(Coordinate source)
        {
            return new CoordenadaDTO { Longitude = source.X, Latitude = source.Y };
        }

        public Coordinate ToCoordinate()
        {
            return new Coordinate(Longitude, Latitude);
        }
    }
}
