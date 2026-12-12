using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace WebServices
{
    public abstract class BaseWebservice
    {
        protected static HttpClient CreateClient(string BaseUrl)
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl)
            };
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }

        protected static void SetApiKeyHeader(HttpClient client, string value, string headerName = "ApiKey")
        {
            client.DefaultRequestHeaders.Add(headerName, value);
        }
    }
}
