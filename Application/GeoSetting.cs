using Domain.Repository;
using Microsoft.Extensions.Configuration;
using Repository.PostgreSQL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServices;
using WebServices.Interfaces;
using WebServices.Models.Geolocation;

using NetTopologySuite.Geometries;
using Logging;
using Domain.Entities;

namespace Application
{
    public class GeoSetting
    {
        private readonly IEstabelecimentoMaintenanceRepository repository;
        private readonly IGeocodeWebservice webservice;
        private readonly ConcurrentEstabUpdater updater;
        private readonly ILogger logger;
        private readonly double MaxAccuracy = 1_000;
        private int numUpdated = 0;

        public GeoSetting(IConfiguration configuration, string? uf, string? codigoMunicipio)
        {
            logger = new FileLogger();
            webservice = new GeocodeWebservice(configuration);
            repository = new EstabelecimentoRepository(configuration, logger, new CnaeRepository(configuration), new EmpresaRepository(configuration));

            updater = new ConcurrentEstabUpdater(repository, logger, (estab) => CallApi(estab), (estab, amount) => ReadFromDb(estab, amount, uf, codigoMunicipio), (repo, estab) => UpdateDatabase(repo, estab));
        }

        #region Update geolocation

        public void Update()
        {
            updater.DoWork();
        }

        private static IEnumerable<Estabelecimento> ReadFromDb(IEstabelecimentoMaintenanceRepository repository, int Amount, string? uf, string? codigoMunicipio)
        {
            return repository.ListarSemConsultadoGeolocation(Amount, uf, codigoMunicipio);
        }

        private void CallApi(IEnumerable<Estabelecimento> estabelecimentos)
        {
            var enderecos = estabelecimentos.Select(e => new EnderecoRequest
            {
                Uf = e.Uf,
                Cep = e.Cep ?? "",
                Bairro = e.Bairro,
                Rua = e.Logradouro,
                Logradouro = e.Logradouro,
                TipoLogradouro = e.TipoDeLogradouro,
                Cidade = e.Endereco?.Municipio?.Descricao,
                CodigoIdentificador = e.Cnpj
            }).ToList();

            var resultados = webservice.ConsultarEnderecos(enderecos);

            foreach (var e in estabelecimentos)
            {
                var result = resultados.Find(end => end.CodigoIdentificador == e.Cnpj)?.Localizacao;

                if (result != null && result.Raio <= MaxAccuracy)
                {
                    e.Geolocation = new Point(new Coordinate(result.Longitude, result.Latitude));
                    e.UltimaAlteracaoEndereco = DateTime.Now;
                    e.Accuracy = result.Raio;
                }
            }
        }

        private void UpdateDatabase(IEstabelecimentoMaintenanceRepository repository, IEnumerable<Estabelecimento> estabelecimentos)
        {
            repository.SalvarGeolocation(estabelecimentos);
            numUpdated += estabelecimentos.Count();
            Console.WriteLine($"Atualizados {numUpdated} endereços");
        }

        #endregion

        #region Outras funções

        public void ResetarConsultado()
        {
            LoopDbFunction(() => repository.ResetarConsultadoGeolocation());
        }

        public void VerificarAlteracoesEndereco()
        {
            LoopDbFunction(() => repository.VerificarAlteracoesEndereco());
        }

        private void LoopDbFunction(Func<int> func)
        {
            int current = 0, total = 0;
            while ((current = func()) > 0)
            {
                total += current;
                Console.WriteLine($"{total} endereços atualizados.");
            }
        }

        #endregion
    }
}
