using Dapper;

using Domain.DataFilter;
using Domain.DataOrder;
using Domain.Entities;
using Domain.Repository;

using Logging;

using Microsoft.Extensions.Configuration;

using NetTopologySuite.Geometries;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Transactions;

namespace Repository.PostgreSQL.Entity
{
    public class EstabelecimentoRepository : BaseRepository, IEstabelecimentoRepository, IEstabelecimentoMaintenanceRepository
    {
        private readonly ILogger logger;
        private readonly ICnaeRepository cnaeRepository;
        private readonly IEmpresaRepository empresaRepository;

        public EstabelecimentoRepository(IConfiguration configuration, ILogger logger, ICnaeRepository cnaeRepository, IEmpresaRepository empresaRepository) : base(configuration)
        {
            this.logger = logger;
            this.cnaeRepository = cnaeRepository;
            this.empresaRepository = empresaRepository;
        }

        #region "Metodos customizados para ações específicas no banco"

        public IEnumerable<Estabelecimento> ListarSemConsultadoGeolocation(int quantMax, string? uf, string? codigoMunicipio)
        {
            using var conn = GetConnection();

            var condicao = new StringBuilder();

            if (!string.IsNullOrEmpty(uf))
            {
                condicao.Append(" AND Es.Uf = @uf");
            }

            if (!string.IsNullOrEmpty(codigoMunicipio))
            {
                condicao.Append(" AND Es.CodigoMunicipio = @codigoMunicipio");
            }

            var query = $@"
            SELECT * FROM Estabelecimento Es
            INNER JOIN Municipio Mu ON Mu.Codigo = Es.CodigoMunicipio
			LEFT JOIN Endereco Ender ON Ender.CnpjBasico = Es.CnpjBasico AND
				Ender.CnpjOrdem = Es.CnpjOrdem AND Ender.CnpjDigitoVerificador = Es.CnpjDigitoVerificador
            WHERE Ender.CnpjBasico IS NULL OR (Ender.consultadoGeolocation = FALSE)
            {condicao}
            LIMIT {quantMax};";

            return conn.Query<Estabelecimento, Municipio, Estabelecimento>(query, (es, mu) =>
            {
                es.Endereco = new Endereco
                {
                    Municipio = mu
                };
                return es;
            }, param: new { uf, codigoMunicipio }, splitOn: "Codigo");
        }

        public void SalvarGeolocation(IEnumerable<Estabelecimento> resultados)
        {
            using var conn = GetConnection();
            var transaction = conn.BeginTransaction();

            var values = new StringBuilder();

            try
            {
                foreach (var estab in resultados)
                {
                    if (values.Length > 0)
                    {
                        values.Append(',');
                    }
                    values.Append('(');
                    // Key
                    values.Append($"'{estab.CnpjBasico}'");
                    values.Append(',');
                    values.Append($"'{estab.CnpjOrdem}'");
                    values.Append(',');
                    values.Append($"'{estab.CnpjDigitoVerificador}'");
                    values.Append(',');

                    // Endereco
                    values.Append($"'{estab.TipoDeLogradouro}'");
                    values.Append(',');
                    values.Append($"'{estab.Logradouro}'");
                    values.Append(',');
                    values.Append($"'{estab.Numero}'");
                    values.Append(',');
                    values.Append($"'{estab.Complemento}'");
                    values.Append(',');
                    values.Append($"'{estab.Bairro}'");
                    values.Append(',');
                    values.Append($"'{estab.Cep}'");
                    values.Append(',');
                    values.Append($"'{estab.Uf}'");
                    values.Append(',');
                    values.Append($"'{estab.CodigoMunicipio}'");
                    values.Append(',');

                    // Geolocation e accuracy
                    if (estab.Geolocation != null)
                    {
                        double longitude = estab.Geolocation.Coordinate.X, latitude = estab.Geolocation.Coordinate.Y;
                        values.Append($"ST_MAKEPOINT({longitude.ToString(DotNumberFormatInfo)}, {latitude.ToString(DotNumberFormatInfo)})");
                    }
                    else
                    {
                        values.Append("NULL");
                    }
                    values.Append(',');
                    values.Append((estab.Accuracy ?? 0).ToString(DotNumberFormatInfo));
                    values.Append(',');

                    // Consultado geolocation e data de alteracao
                    values.Append("TRUE,CURRENT_TIMESTAMP");

                    values.Append(')');
                }

                var query = @$"INSERT INTO Endereco
                    (CnpjBasico, CnpjOrdem, CnpjDigitoVerificador, TipoDeLogradouro, Logradouro, Numero,
                        Complemento, Bairro, Cep, Uf, CodigoMunicipio, Geolocation, Accuracy,
                        ConsultadoGeolocation, UltimaAlteracaoEndereco)
                    VALUES
                    {values}
                    ON CONFLICT (CnpjBasico, CnpjOrdem, CnpjDigitoVerificador)
                    DO UPDATE SET
                        TipoDeLogradouro = EXCLUDED.TipoDeLogradouro,
                        Logradouro = EXCLUDED.Logradouro,
                        Numero = EXCLUDED.Numero,
                        Complemento = EXCLUDED.Complemento,
                        Bairro = EXCLUDED.Bairro,
                        Cep = EXCLUDED.Cep,
                        Uf = EXCLUDED.Uf,
                        CodigoMunicipio = EXCLUDED.CodigoMunicipio,
                        Geolocation = EXCLUDED.Geolocation,
                        Accuracy = EXCLUDED.Accuracy,
                        ConsultadoGeolocation = TRUE,
                        UltimaAlteracaoEndereco = CURRENT_TIMESTAMP
                    ";

                conn.Execute(query, transaction: transaction);

                transaction.Commit();
            }
            catch (Exception e)
            {
                logger.Log(e.Message + "\n" + e.StackTrace, "Error");
                Console.WriteLine($"{e.Message}\n{e.StackTrace}");
                transaction.Rollback();
            }
        }

        public int ResetarConsultadoGeolocation()
        {
            const int NumLines = 10_000;

            using var conn = GetConnection();
            var transaction = conn.BeginTransaction();

            int affected = 0;

            var query = @$"
            UPDATE endereco SET ConsultadoGeolocation = FALSE
            FROM (SELECT * FROM endereco WHERE ConsultadoGeolocation = TRUE LIMIT {NumLines}) AS sub
            WHERE endereco.cnpjbasico = sub.cnpjbasico AND endereco.cnpjordem = sub.cnpjordem AND endereco.cnpjdigitoverificador = sub.cnpjdigitoverificador";

            try
            {
                affected = conn.Execute(query);
                transaction.Commit();
            }
            catch (Exception e)
            {
                logger.Log(e.Message + "\n" + e.StackTrace, "Error");
                Console.WriteLine($"{e.Message}\n{e.StackTrace}");
                transaction.Rollback();
            }

            return affected;
        }

        public int VerificarAlteracoesEndereco()
        {
            const int NumLines = 1_000;

            using var conn = GetConnection();
            var transaction = conn.BeginTransaction();

            int affected = 0;

            // TODO: Resetar geolocation?
            var query = @$"
            UPDATE endereco SET ConsultadoGeolocation = FALSE
            FROM (
                SELECT * FROM endereco e
                INNER JOIN Estabelecimento es ON 
                    e.cnpjbasico = es.cnpjbasico AND
                    e.cnpjordem = es.cnpjordem AND
                    e.cnpjdigitoverificador = es.cnpjdigitoverificador
                WHERE ConsultadoGeolocation = TRUE AND Geolocation IS NOT NULL AND
                (
                    e.logradouro <> es.logradouro OR
                    e.numero <> es.numero OR
                    e.complemento <> es.complemento OR
                    e.bairro <> es.bairro OR
                    e.cep <> es.cep OR
                    e.uf <> es.uf OR
                    e.codigomunicipio <> es.codigomunicipio
                )
                LIMIT {NumLines}
            ) AS sub
            WHERE endereco.cnpjbasico = sub.cnpjbasico AND endereco.cnpjordem = sub.cnpjordem AND endereco.cnpjdigitoverificador = sub.cnpjdigitoverificador";

            try
            {
                affected = conn.Execute(query);
                transaction.Commit();
            }
            catch (Exception e)
            {
                logger.Log(e.Message + "\n" + e.StackTrace, "Error");
                Console.WriteLine($"{e.Message}\n{e.StackTrace}");
                transaction.Rollback();
            }

            return affected;
        }

        #endregion

        #region "Metodos de consultas por cnpj e geolocation"

        private static StringBuilder MontarFiltro(EstabelecimentoFilter? filtro)
        {
            var builder = new StringBuilder();

            if (filtro != null)
            {
                builder.Append("WHERE 0=0 ");

                var cnaes = filtro?.Cnaes?.Codigos;
                if (cnaes != null && cnaes.Length > 0)
                {
                    var cnaesStr = string.Join(",", cnaes.Select(c => $"'{c}'"));

                    builder.Append($@" AND Es.CodigoCnaeFiscalPrincipal IN ({cnaesStr})");

                    if (filtro?.Cnaes?.Secundario == true)
                    {
                        builder.Append(@$" OR string_to_array(cnaefiscalsecundaria, ',') @> ARRAY[{cnaesStr}] ");
                    }
                }

                if (!string.IsNullOrEmpty(filtro?.Empresa?.CnpjBasico))
                {
                    builder.Append(" AND Es.CnpjBasico = @CnpjBasico");
                }

                if (!string.IsNullOrEmpty(filtro?.Cnpj))
                {
                    builder.Append(" AND Es.CnpjBasico = @CnpjBasico AND Es.CnpjOrdem = @CnpjOrdem AND Es.CnpjDigitoVerificador = @CnpjDigitoVerificador");
                }

                if (filtro?.CercaRaio != null)
                {
                    builder.Append(" AND ST_DWithin(Geolocation, @Origem, @Raio)");
                }

                if (filtro?.CercaPoligono != null)
                {
                    builder.Append(" AND ST_INTERSECTS(ST_BUFFER(@Poligono, @Accuracy, 'join=mitre'), Ender.geolocation)");
                }
            }

            return builder;
        }

        private static StringBuilder MontarOrdenacao(EstabelecimentoOrder? ordenacao)
        {
            var builder = new StringBuilder();

            if (ordenacao != null)
            {
                var campo = ordenacao.Campo switch
                {
                    EstabelecimentoOrder.EstabelecimentoField.Cnpj => "CnpjBasico,CnpjOrdem,CnpjDigitoVerificador",
                    _ => Enum.GetName(ordenacao.Campo) ?? throw new ArgumentException("", nameof(ordenacao))
                };

                builder = MontarOrderBy(campo, ordenacao.Tipo);
            }

            return builder;
        }

        public async Task<IEnumerable<Estabelecimento>> Get(int Offset, int Limit, EstabelecimentoFilter? Filtro, EstabelecimentoOrder? Ordenacao)
        {
            try
            {
                using var conn = await GetConnectionAsync();
                var listaCnaes = cnaeRepository.GetAll();

                var condicao = MontarFiltro(Filtro);
                var ordenacao = MontarOrdenacao(Ordenacao);

                string CnpjBasico = "", CnpjOrdem = "", CnpjDigitoVerificador = "";
                if (!string.IsNullOrEmpty(Filtro?.Cnpj))
                {
                    CnpjBasico = Filtro.Cnpj.Substring(0, 8);
                    CnpjOrdem = Filtro.Cnpj.Substring(8, 4);
                    CnpjDigitoVerificador = Filtro.Cnpj.Substring(12, 2);
                }
                else if (!string.IsNullOrEmpty(Filtro?.Empresa?.CnpjBasico))
                {
                    CnpjBasico = Filtro.Empresa.CnpjBasico;
                }

                var param = new
                {
                    CnpjBasico,
                    CnpjOrdem,
                    CnpjDigitoVerificador,
                    Filtro?.CercaRaio?.Raio,
                    Origem = Filtro?.CercaRaio?.MakePoint(),
                    Filtro?.CercaPoligono?.Accuracy,
                    Poligono = Filtro?.CercaPoligono?.MakePolygon(),
                };

                Task<Empresa?>? empresa = null;
                if (!string.IsNullOrEmpty(CnpjBasico))
                {
                    empresa = empresaRepository.GetByCnpjBasico(CnpjBasico);
                }

                var query = @$"SELECT
	                Es.*,
                    Ender.Geolocation as Geolocation, Ender.Accuracy, Ender.UltimaAlteracaoEndereco,
                    Em.*, Sm.*, Qua.*, Mu.*, C.*, Na.*
	            FROM Estabelecimento Es 
                INNER JOIN Empresa Em ON Em.CnpjBasico = Es.CnpjBasico
                LEFT JOIN SimplesMei Sm ON Sm.CnpjBasico = Em.CnpjBasico
                LEFT JOIN QualificacaoDeSocio Qua ON Em.CodigoQualificacaoResponsavel = Qua.Codigo
                INNER JOIN Municipio Mu ON Mu.Codigo = Es.CodigoMunicipio
                INNER JOIN Cnae C ON C.Codigo = Es.CodigoCnaeFiscalPrincipal
                INNER JOIN NaturezaJuridica Na ON Na.Codigo = Em.CodigoNaturezaJuridica
                LEFT JOIN Endereco Ender ON Ender.CnpjBasico = Es.CnpjBasico AND Ender.CnpjOrdem = Es.CnpjOrdem AND Ender.CnpjDigitoVerificador = Es.CnpjDigitoVerificador
                {condicao}
                {ordenacao}
                LIMIT {Limit} OFFSET {Offset}";

                var result = await conn.QueryAsync<Estabelecimento, Empresa, SimplesMei, QualificacaoDeSocio, Municipio, Cnae, NaturezaJuridica, Estabelecimento>(query,
                     (obj, em, sim, qua, mun, cnae, nat) =>
                     {
                         obj.Empresa = em;
                         obj.Empresa.InfoSimplesNacionalMei = sim;
                         obj.Empresa.NaturezaJuridica = nat;
                         obj.Empresa.QualificacaoResponsavel = qua;
                         obj.Endereco = new Endereco
                         {
                             Logradouro = obj.Logradouro,
                             TipoDeLogradouro = obj.TipoDeLogradouro,
                             Bairro = obj.Bairro,
                             Numero = obj.Numero,
                             Cep = obj.Cep,
                             Complemento = obj.Complemento,
                             Municipio = mun,
                             NomeDaCidadeNoExterior = obj.NomeDaCidadeNoExterior,
                             Uf = obj.Uf,
                             // TODO
                             UltimaAlteracaoEndereco = obj.UltimaAlteracaoEndereco,
                             Geolocation = obj.Geolocation,
                             Accuracy = obj.Accuracy,
                         };
                         obj.CnaeFiscalPrincipal = cnae;

                         if (!string.IsNullOrEmpty(obj.CnaeFiscalSecundaria))
                         {
                             var cnaes = obj.CnaeFiscalSecundaria.Split(',');

                             foreach (var codigo in cnaes)
                             {
                                 obj.CnaesFiscaisSecundarios.Add(listaCnaes.First(c => c.Codigo == codigo));
                             }
                         }

                         return obj;
                     }, param: param, splitOn: "CnpjBasico,CnpjBasico,Codigo,Codigo,Codigo,Codigo");

                if (empresa != null)
                {
                    var e = await empresa;

                    if (e != null && e.Socios.Count > 0)
                    {
                        foreach (var estab in result)
                        {
                            if (estab != null && estab.Empresa != null)
                            {
                                estab.Empresa.Socios = e.Socios;
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception e)
            {
                logger.Log(e.Message + "\n" + e.StackTrace, "Error");
                throw;
            }
        }

        #endregion
    }
}
