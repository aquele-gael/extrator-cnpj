using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;

using Domain.Repository;

using Microsoft.Extensions.Configuration;

namespace Repository.PostgreSQL
{
    public class LastUpdatedRepository : BaseRepository, ILastUpdatedRepository
    {
        public LastUpdatedRepository(IConfiguration configuration) : base(configuration)
        {
        }

        public bool IsFileUpToDate(string Name)
        {
            using var conn = GetConnection();

            return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM LASTUPDATED WHERE NOME = @Name", new { Name }) > 0;
        }

        public void Reset()
        {
            using var conn = GetConnection();
            conn.Execute("DELETE FROM LASTUPDATED");
        }

        public void SaveFile(string Name)
        {
            using var conn = GetConnection();

            conn.Execute("INSERT INTO LASTUPDATED VALUES (@Name) ON CONFLICT DO NOTHING", new { Name });
        }
    }
}
