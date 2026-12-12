using Domain;
using Domain.Repository;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using Logging;

namespace Repository.PostgreSQL
{
    public class EntityRepository : BaseRepository, IEntityRepository
    {
        private readonly static string[] AltSchemaEntities = new string[] { "estabelecimento", "empresa", "socio", "simplesmei" };
        private readonly EntitySchema schema;
        private readonly ILogger logger;
        private readonly string dbSchema;

        public EntityRepository(IConfiguration configuration, bool resumeImport, EntitySchema schema, ILogger logger) : base(configuration)
        {
            this.schema = schema;
            this.logger = logger;
            dbSchema = UseAltSchema() ? resumeImport ? GetCurrentSchemaName() : GetAltSchemaName() + "." : "";
        }

        private bool UseAltSchema()
        {
            return AltSchemaEntities.Contains(schema.Name.ToLower());
        }

        public void InsertMultiple(string values)
        {
            var columns = string.Join(",", schema.Properties);
            using var conn = GetConnection();
            var transaction = conn.BeginTransaction();

            var query = $"INSERT INTO {dbSchema}{schema.Name} ({columns}) VALUES {values} ON CONFLICT DO NOTHING";

            try
            {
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
    }
}
