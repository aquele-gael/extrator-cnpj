using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Services.Interfaces;

namespace API.Middlewares
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate next;
        const string APIKEY = "ApiKey";
        public ApiKeyMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context, IApiKeyService AcessoService)
        {
            if (context.Request.Method == "POST")
            {
                if (!context.Request.Headers.TryGetValue(APIKEY, out var extractedApiKey))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Api key não fornecida.");

                    return;
                }

                if (!AcessoService.ValidateKey(extractedApiKey))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Api key não autorizada!");

                    return;
                }
            }

            await next(context);
        }
    }
}
