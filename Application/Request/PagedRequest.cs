using Domain.Exceptions;

using HotChocolate;

namespace Application.Requests
{
    [GraphQLDescription("Parâmetros que controlam a paginação da consulta de dados")]
    public class PagedRequest
    {
        [GraphQLDescription("Número de registros a serem ignorados na paginação")]
        public int Offset { get; set; }
        [GraphQLDescription("Número que define o limite de registros a serem retornados")]
        public int Limit { get; set; }

        public PagedRequest(int Offset, int Limit)
        {
            if (Offset < 0)
            {
                throw new DomainException("Parâmetro offset abaixo do mínimo permitido (0)", "offset");
            }

            if (Limit > MaxLimit)
            {
                throw new DomainException("Parâmetro limit excedido ao máximo permitido (1000)", "limit");
            }

            this.Offset = Offset;
            this.Limit = Limit;
        }

        [GraphQLIgnore]
        public const int MaxLimit = 1000;
    }
}
