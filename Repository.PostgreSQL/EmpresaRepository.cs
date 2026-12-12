using Dapper;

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
    public class EmpresaRepository : BaseRepository, IEmpresaRepository
    {
        public EmpresaRepository(IConfiguration configuration) : base(configuration)
        {
        }

        public async Task<Empresa?> GetByCnpjBasico(string CnpjBasico)
        {
            using var conn = await GetConnectionAsync();

            var query = $@"
            SELECT * FROM Empresa E
            LEFT JOIN SimplesMei Si ON E.CnpjBasico = Si.CnpjBasico
            LEFT JOIN Socio S ON S.CnpjBasico = E.CnpjBasico
            INNER JOIN NaturezaJuridica N ON N.Codigo = E.CodigoNaturezaJuridica
            LEFT JOIN QualificacaoDeSocio Q ON Q.Codigo = E.CodigoQualificacaoResponsavel
            WHERE E.CnpjBasico = @CnpjBasico";

            Empresa? empresa = null;

            await conn.QueryAsync<Empresa, SimplesMei, Socio, NaturezaJuridica, QualificacaoDeSocio, Empresa>(query, (e, sim, so, nat, qua) =>
            {
                if (empresa == null)
                {
                    empresa = e;
                    empresa.NaturezaJuridica = nat;
                    empresa.QualificacaoResponsavel = qua;
                    empresa.InfoSimplesNacionalMei = sim;
                }

                if (so != null)
                {
                    empresa.Socios.Add(so);
                }

                return empresa;
            }, param: new { CnpjBasico }, splitOn: "CnpjBasico,CnpjBasico,Codigo,Codigo");

            return empresa;
        }
    }
}
