using Application.Services.Interfaces;

using Domain.Entities;
using Domain.Repository;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.Services
{
    public class ApiKeyService : BaseService, IApiKeyService
    {
        private readonly IApiKeyRepository repository;

        public ApiKeyService(MapperConfigProvider provider, IApiKeyRepository repository) : base(provider)
        {
            this.repository = repository;
        }

        public bool ValidateKey(string ApiKey)
        {
            return repository.GetByKey(ApiKey) != null;
        }

        public IEnumerable<ApiKey> ListKeys()
        {
            return repository.GetAll();
        }

        public void SaveNewKey(string Nome)
        {
            repository.SaveNewKey(Nome);
        }
    }
}