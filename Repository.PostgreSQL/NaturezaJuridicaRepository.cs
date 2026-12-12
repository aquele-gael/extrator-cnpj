using Dapper;
using Domain.Entities;
using Domain.Repository;

using Microsoft.Extensions.Configuration;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DTOs;
using Domain.DataFilter;
using Domain.DataOrder;

namespace Repository.PostgreSQL.Entity
{
    public class NaturezaJuridicaRepository : BaseRepository, INaturezaJuridicaRepository
    {
        public NaturezaJuridicaRepository(IConfiguration configuration) : base(configuration)
        {
        }

        public IEnumerable<NaturezaJuridica> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            using var conn = GetConnection();

            var condicao = MontarWhereSimples(filtro);
            var order = ordenacao != null ? MontarOrderBy(Enum.GetName(ordenacao.Campo) ?? "", ordenacao.Tipo) : new StringBuilder();

            var query = $@"
            SELECT * FROM NaturezaJuridica
            {condicao}
            {order}
            LIMIT {Limit} OFFSET {Offset}";

            return conn.Query<NaturezaJuridica>(query, filtro);
        }

    }
}
