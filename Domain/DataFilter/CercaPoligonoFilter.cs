using Domain.DTOs;
using Domain.Exceptions;

using HotChocolate;

using NetTopologySuite.Geometries;

namespace Domain.DataFilter
{
    [GraphQLDescription("Parâmetros para a consulta por cerca geográfica na forma de um polígono")]
    public class CercaPoligonoFilter
    {
        [GraphQLDescription("Coordenadas para formação do polígono. O primeiro e o último elementos devem ser a mesma coordenada geográfica para que o polígono seja fechado")]
        public List<CoordenadaDTO> Coordenadas { get; set; }

        [GraphQLDescription("(Opcional) Valor inteiro em que se define uma taxa em metros para expandir o polígono. O valor padrão é 0")]
        public int? Accuracy { get; set; } 

        public CercaPoligonoFilter(List<CoordenadaDTO> Coordenadas, int? Accuracy)
        {
            this.Coordenadas = Coordenadas;
            this.Accuracy = Accuracy;

            if (Coordenadas.Count < 4)
            {
                throw new DomainException("Quantidade de coordenadas insuficiente", "Vertices insuficientes");
            }

            if (!Coordenadas.First().Equals(Coordenadas.Last()))
            {
                throw new DomainException("Polígono não fechado. O polígono deve iniciar e finalizar na mesma coordenada", "Polígono aberto");
            }
            
            if(Accuracy < 0)
            {
                throw new DomainException("Accuracy deve ser positiva, para expandir o polígono", "Accuracy negativa");
            }
        }

        [GraphQLIgnore]
        public Polygon MakePolygon()
        {
            var vertices = Coordenadas.Select(c => c.ToCoordinate()).ToArray();

            return new Polygon(new LinearRing(vertices)); 
        }
    }
}