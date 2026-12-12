using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IApiKeyRepository
    {
        ApiKey? GetByKey(string ApiKey);
        IEnumerable<ApiKey> GetAll();
        void SaveNewKey(string Nome);
    }
}