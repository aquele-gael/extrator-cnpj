using Dapper;
using Domain.Entities;
using Domain.Repository;
using NetTopologySuite.Geometries;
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
    public class CnaeRepository : BaseRepository, ICnaeRepository
    {
        private static List<Cnae> All { get; set; } = new();

        public CnaeRepository(IConfiguration config) : base(config)
        {
        }

        public IEnumerable<Cnae> GetAll()
        {
            if (All.Count > 0)
            {
                return All;
            }

            All = ReadAllFromDb();
            return All;
        }

        private List<Cnae> ReadAllFromDb()
        {
            using var conn = GetConnection();
            return conn.Query<Cnae>($"SELECT * FROM Cnae").ToList();
        }

        public IEnumerable<CnaeAggregate> ListarCnaesRaio(Point Origem, double Raio, List<string>? cnaes, bool? secundario)
        {
            using var conn = GetConnection();

            var query = @"
                SELECT C.Codigo, C.Nome, Count(*) as Quantidade FROM Estabelecimento Es
                INNER JOIN Cnae C ON C.Codigo = Es.CodigoCnaeFiscalPrincipal
                WHERE ST_DWithin(Geolocation, @Origem, @Raio)
                AND (Es.situacaocadastral = '02' OR Es.situacaocadastral = '03')
                {{{FILTRO_CNAE}}}
                GROUP BY C.Codigo, C.Nome ORDER BY Count(*) DESC";

            string filtroCnae;
            if (cnaes != null && cnaes.Count > 0)
            {
                var cnaeStr = string.Join(",", cnaes.Select(c => $"'{c}'"));

                filtroCnae = $@"AND C.Codigo IN ({cnaeStr}) ";

                if (secundario == true)
                {
                    filtroCnae += $@" OR EXISTS (
                    SELECT * FROM EstabCnaeSec sec WHERE
                    sec.CodigoCnae IN ({cnaeStr}))
                    ";
                }
            }
            else
            {
                filtroCnae = "";
            }


            return conn.Query<CnaeAggregate>(query.Replace("{{{FILTRO_CNAE}}}", filtroCnae), new { Origem, Raio });
        }

        public IEnumerable<CnaeAggregate> ListarCnaesPoligono(Polygon poligono, List<string>? cnaes, bool? secundario)
        {
            using var conn = GetConnection();

            var query = @"SELECT C.codigo, C.nome, COUNT(*) AS Quantidade
            FROM Estabelecimento Es INNER JOIN Cnae c ON C.codigo = Es.CodigoCnaeFiscalPrincipal
            WHERE ST_INTERSECTS( @poligono, es.geolocation)
            AND (Es.situacaocadastral = '02' OR Es.situacaocadastral = '03')
            {{{FILTRO_CNAE}}}
            GROUP BY C.Codigo, C.Nome ORDER BY Count(*) DESC;
            ";

            string filtroCnae;
            if (cnaes != null && cnaes.Count > 0)
            {
                var cnaeStr = string.Join(",", cnaes.Select(c => $"'{c}'"));

                filtroCnae = $@"AND C.Codigo IN ({cnaeStr}) ";

                if (secundario == true)
                {
                    filtroCnae += $@" OR EXISTS (
                    SELECT * FROM EstabCnaeSec sec WHERE
                    sec.CodigoCnae IN ({cnaeStr}))
                    ";
                }
            }
            else
            {
                filtroCnae = "";
            }

            return conn.Query<CnaeAggregate>(query.Replace("{{{FILTRO_CNAE}}}", filtroCnae), new { poligono });
        }

        public IEnumerable<Cnae> Get(int Offset, int Limit, SimpleEntityFilter? filtro, SimpleEntityOrder? ordenacao)
        {
            using var conn = GetConnection();

            var condicao = MontarWhereSimples(filtro);
            var order = ordenacao != null ? MontarOrderBy(Enum.GetName(ordenacao.Campo) ?? "", ordenacao.Tipo) : new StringBuilder();

            var query = $@"
            SELECT * FROM Cnae
            {condicao}
            {order}
            LIMIT {Limit} OFFSET {Offset}";

            return conn.Query<Cnae>(query, filtro);
        }
    }
}
