using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using Npgsql;
using NetTopologySuite.Geometries;
using System.Data;
using NpgsqlTypes;
using System.Globalization;
using Domain.DataOrder;
using Domain.DataFilter;

namespace Repository.PostgreSQL
{
    internal class GeographyTypeMapper : SqlMapper.TypeHandler<Point>
    {
        public override void SetValue(IDbDataParameter parameter, Point value)
        {
            if (parameter is NpgsqlParameter npgsqlParameter)
            {
                npgsqlParameter.NpgsqlDbType = NpgsqlDbType.Geography;
                npgsqlParameter.NpgsqlValue = value;
            }
            else
            {
                throw new ArgumentException("", nameof(parameter));
            }
        }

        public override Point Parse(object value)
        {
            if (value is Point geometry)
            {
                return geometry;
            }

            throw new ArgumentException("", nameof(value));
        }
    }

    public class PolygonTypeMapper : SqlMapper.TypeHandler<Polygon>
    {
        public override void SetValue(IDbDataParameter parameter, Polygon value)
        {
            if (parameter is NpgsqlParameter npgsqlParameter)
            {
                npgsqlParameter.NpgsqlDbType = NpgsqlDbType.Geography;
                npgsqlParameter.NpgsqlValue = value;
            }
            else
            {
                throw new ArgumentException("", nameof(value));
            }
        }

        public override Polygon Parse(object value)
        {
            if (value is Polygon geometry)
            {
                return geometry;
            }

            throw new ArgumentException("", nameof(value));
        }
    }

    public class BaseRepository
    {
        private static bool PostgisConfigured = false;
        private readonly string ConnectionString;
        protected readonly NumberFormatInfo DotNumberFormatInfo = new() { NumberDecimalSeparator = "." };

        private static void EnsurePostgisIsConfigured()
        {
            if (!PostgisConfigured)
            {
                NpgsqlConnection.GlobalTypeMapper.UseNetTopologySuite(geographyAsDefault: true);
                SqlMapper.AddTypeHandler(new GeographyTypeMapper());
                SqlMapper.AddTypeHandler(new PolygonTypeMapper());
                PostgisConfigured = true;
            }
        }

        public BaseRepository(IConfiguration configuration)
        {
            ConnectionString = configuration["postgresql.connectionString"];

            EnsurePostgisIsConfigured();
        }

        #region Scripts e atualização

        private static string? GetUpgradeScript(int version)
        {
            return GetScript($"v{version}");
        }

        private static string? GetScript(string name)
        {
            var assembly = Assembly.GetExecutingAssembly();

            var resourceName = $"{assembly.GetName().Name}.Scripts.{name}.sql";

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                return null;
            }

            using var reader = new StreamReader(stream);

            return reader.ReadToEnd();
        }

        public static int GetLatestDatabaseVersion()
        {
            int current = 0;
            string? content;

            do
            {
                content = GetUpgradeScript(current++);
            } while (!string.IsNullOrEmpty(content));

            return current;
        }

        private void ExecuteScript(string name, string schema = "")
        {
            var script = GetScript(name);
            if (string.IsNullOrEmpty(script))
                return;

            if (!string.IsNullOrEmpty(schema))
            {
                script = script.Replace("{{SCHEMA}}", schema);
            }

            using var conn = GetConnection();
            conn.Execute(script);
        }

        public void RunPrepareScript(string schema)
        {
            ExecuteScript("alt_prepare", schema);
        }

        public void RunFinishScript(string schema)
        {
            ExecuteScript("alt_finish", schema);
        }

        public void RunIndexesScript(string schema)
        {
            ExecuteScript("indexes", schema);
        }

        public void BeginSchemaMigration()
        {
            RunPrepareScript(GetAltSchemaName());
        }

        public void EndSchemaMigration()
        {
            var alt = GetAltSchemaName();
            RunFinishScript(alt);
            try
            {
                RunIndexesScript(alt);
            }
            catch { }
            SaveCurrentSchemaName(alt);
        }

        public void PerformUpgrade()
        {
            int currentVersion = GetDatabaseVersion(), latestVersion = GetLatestDatabaseVersion();

            try
            {
                while (currentVersion < latestVersion)
                {
                    using var Connection = GetConnection();

                    var script = GetUpgradeScript(currentVersion);
                    if (script == null)
                    {
                        return;
                    }

                    Connection.Execute(script);

                    Connection.Execute("INSERT INTO DbUpgrade (Version, DateInstalled) VALUES (@current, CURRENT_DATE)", new { current = currentVersion + 1 });
                    currentVersion = GetDatabaseVersion();

                    Console.WriteLine($"Successfully performed upgrade to database version {currentVersion}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"An error occurred when performing database upgrade: {e.Message}\n{e.StackTrace}");
            }
        }

        public int GetDatabaseVersion()
        {
            using var conn = GetConnection();
            int version;

            try
            {
                version = conn.QuerySingle<int>("SELECT COALESCE(MAX(Version), 0) FROM DbUpgrade");
            }
            catch (Exception e)
            {
                if (e is not NpgsqlException)
                {
                    Console.WriteLine($"Something wrong occurred when checking database version: {e.Message}");
                    throw;
                }
                version = 0;
            }

            return version;
        }

        #endregion

        #region Parâmetros do banco
        public string GetDatabaseConfig(string name, string defaultValue = "")
        {
            using var conn = GetConnection();
            var result = defaultValue;

            try
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT VALUE FROM DBCONFIG WHERE NAME = @name";
                cmd.Parameters.AddWithValue("@name", NpgsqlDbType.Text, name);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    result = reader.GetString(0);
                }
            }
            catch { }

            return result;
        }

        public void SaveDatabaseConfig(string name, string value)
        {
            using var conn = GetConnection();

            var query = "INSERT INTO DBCONFIG (NAME, VALUE) VALUES (@name, @value) ON CONFLICT(NAME) DO UPDATE SET VALUE = @value";
            conn.Execute(query, new { name, value });
        }

        public string GetCurrentSchemaName()
        {
            return GetDatabaseConfig("currentschema", "beta");
        }

        public void SaveCurrentSchemaName(string name)
        {
            SaveDatabaseConfig("currentschema", name);
        }

        // Returns the schema name for the monthly update
        public string GetAltSchemaName()
        {
            return GetCurrentSchemaName() == "alpha" ? "beta" : "alpha";
        }

        #endregion

        #region Funções de conexão e execução no banco

        protected static NpgsqlCommand GetCommand(NpgsqlConnection Connection, string query = "")
        {
            var cmd = Connection.CreateCommand();
            cmd.CommandText = query;
            return cmd;
        }

        protected NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            return conn;
        }

        protected async Task<NpgsqlConnection> GetConnectionAsync()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            await conn.OpenAsync();

            return conn;
        }

        #endregion

        #region Utilidades

        protected static StringBuilder MontarOrderBy(string? campo, OrderType? tipo)
        {
            var builder = new StringBuilder();

            if (!string.IsNullOrEmpty(campo) && tipo != null)
            {
                builder.Append("ORDER BY ");

                builder.Append(campo);

                builder.Append(' ');
                builder.Append(tipo switch
                {
                    OrderType.Descending => "DESC",
                    OrderType.Ascending => "ASC",
                    _ => throw new ArgumentException("", nameof(tipo))
                });
            }

            return builder;
        }

        protected static StringBuilder MontarWhereSimples(SimpleEntityFilter? filtro)
        {
            var condicao = new StringBuilder();

            if (!string.IsNullOrEmpty(filtro?.Codigo) || !string.IsNullOrEmpty(filtro?.Descricao))
            {
                condicao.Append("WHERE 0=0");

                if (!string.IsNullOrEmpty(filtro?.Codigo))
                {
                    condicao.Append(" AND Codigo = @Codigo");
                }

                if (!string.IsNullOrEmpty(filtro?.Descricao))
                {
                    condicao.Append(" AND Descricao = @Descricao");
                }
            }

            return condicao;
        }

        #endregion
    }
}
