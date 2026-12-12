using Dapper;
using Domain.Entities;
using Domain.Repository;
using Domain.DTOs;
using Domain.DataFilter;
using Domain.DataOrder;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.PostgreSQL.Entity
{
    public class QualificacaoDeSocioRepository : BaseRepository, IQualificacaoDeSocioRepository
    {
        public QualificacaoDeSocioRepository(IConfiguration configuration) : base(configuration)
        {
        }

        public IEnumerable<QualificacaoDeSocio> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            using var conn = GetConnection();

            var condicao = MontarWhereSimples(filtro);
            var order = ordenacao != null ? MontarOrderBy(Enum.GetName(ordenacao.Campo) ?? "", ordenacao.Tipo) : new StringBuilder();

            var query = $@"
            SELECT * FROM QualificacaoDeSocio
            {condicao}
            {order}
            LIMIT {Limit} OFFSET {Offset}";

            return conn.Query<QualificacaoDeSocio>(query, filtro);
        }

    }
}
