using Dapper;

using Domain.DataFilter;
using Domain.DataOrder;
using Domain.Entities;
using Domain.Repository;

using Microsoft.Extensions.Configuration;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.PostgreSQL.Entity
{
    public class SocioRepository : BaseRepository, ISocioRepository
    {
        public SocioRepository(IConfiguration configuration) : base(configuration)
        {
        }

        public IEnumerable<Socio> GetByCnpjEmpresa(string Cnpj)
        {
            using var conn = GetConnection();
            return conn.Query<Socio, QualificacaoDeSocio, QualificacaoDeSocio, Socio>(@"
            SELECT * FROM Socio S
                INNER JOIN QualificacaoDeSocio Qs ON Qs.Codigo = S.CodigoQualificacaoDeSocio
                LEFT JOIN QualificacaoDeSocio Qr ON Qr.Codigo = S.CodigoQualificacaoDoRepresentanteLegal
                WHERE S.CNPJBASICO = @Cnpj", (s, quaSocio, quaRep) =>
            {
                s.QualificacaoDeSocio = quaSocio;
                s.QualificacaoDoRepresentanteLegal = quaRep;

                return s;
            }, param: new { Cnpj }, splitOn: "CnpjBasico,Codigo,Codigo");
        }
    }
}
