using Domain.DTOs;

using HotChocolate;

using NetTopologySuite.Geometries;

namespace Domain.DataFilter
{
    [GraphQLDescription("Parâmetros para a consulta por cerca geográfica usando um círculo, buscando resultados que estão a uma certa distância do ponto central")]
    public class CercaRaioFilter
    {
        [GraphQLDescription("Ponto de origem para cálculo da cerca geográfica")]
        public CoordenadaDTO Origem { get; set; } = new();
        [GraphQLDescription("Distância máxima do ponto central aos resultados a serem retornados na consulta")]
        public double Raio { get; set; }

        [GraphQLIgnore]
        public Point MakePoint()
        {
            return new Point(Origem.ToCoordinate());
        }
    }
}
