using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServices.Interfaces;
using WebServices.Models.Geolocation;

namespace WebServices
{
    public class GeocodeWebservice : BaseWebservice, IGeocodeWebservice
    {
        private string BaseUrl => configuration["geocode.baseUrl"]
            ?? throw new InvalidOperationException("Configure geocode.baseUrl before using geocoding.");
        private readonly IConfiguration configuration;

        public GeocodeWebservice(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public List<EnderecoResponse> ConsultarEnderecos(List<EnderecoRequest> enderecos)
        {
            using var client = CreateClient(BaseUrl);
            SetApiKeyHeader(client, configuration["geocode.apiKey"]);

            var request = new GeocodeRequest
            {
                Enderecos = enderecos,
                ParametroGeralGeocode = ConstruirParametroGeral()
            };

            var response = client.PostAsJsonAsync("v2/Geocode", request).Result;
            var body = response.Content.ReadAsStringAsync().Result;
            if (response.IsSuccessStatusCode)
            {
                var result = JsonConvert.DeserializeObject<GeocodeResponse>(body);
                return result.Resultados;
            }

            var error = JsonConvert.DeserializeObject<ErrorResponse>(body);
            throw new Exception($"{error.Title} - {error.Detail}");
        }

        private ParametroGeralRequest ConstruirParametroGeral()
        {
            return new ParametroGeralRequest
            {
                InserirCountry = false,
                Solucao = configuration["geocode.solution"] ?? string.Empty,
                ServicosGeocode = new List<ServicoGeocodeRequest>()
                {
                    new ServicoGeocodeRequest
                    {
                        OrdemPreferencial = 1,
                        Servico = "Pelias"
                    }
                },
                PermitirImprecisao = true
            };
        }
    }
}
