using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;
using Dapper;
using Domain.Entities;

namespace Repository.PostgreSQL.Entity
{
    public class ApiKeyRepository : BaseRepository, IApiKeyRepository
    {
        private static IEnumerable<ApiKey>? cache;
        private static DateTime cacheTime = DateTime.Now;

        public ApiKeyRepository(IConfiguration configuration) : base(configuration)
        {
        }

        public IEnumerable<ApiKey> GetAll()
        {
            using var conn = GetConnection();
            return conn.Query<ApiKey>("SELECT Nome, chave::text as Chave FROM ApiKeys");
        }

        public void SaveNewKey(string Nome)
        {
            using var conn = GetConnection();
            var Chave = Guid.NewGuid();

            conn.Execute("INSERT INTO ApiKeys (Nome, Chave) VALUES (@Nome, @Chave)", new { Nome, Chave });
        }

        public ApiKey? GetByKey(string ApiKey)
        {
            if (cache == null || DateTime.Now.Subtract(cacheTime).TotalHours > 12)
            {
                cache = GetAll();
                cacheTime = DateTime.Now;
            }

            return cache.FirstOrDefault(a => a.Chave == ApiKey);
        }
    }
}