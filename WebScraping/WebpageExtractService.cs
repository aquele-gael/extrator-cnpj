using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebScraping
{
    public static class WebpageExtractService
    {
        private static readonly string Url = "https://www.gov.br/receitafederal/pt-br/assuntos/orientacao-tributaria/cadastros/consultas/dados-publicos-cnpj";

        private static readonly Dictionary<WebpageLink.LinkKind, string> Predicates = new()
        {
            { WebpageLink.LinkKind.Empresa, "Dados Abertos CNPJ EMPRESA" },
            { WebpageLink.LinkKind.Estabelecimento, "Dados Abertos CNPJ ESTABELECIMENTO" },
            { WebpageLink.LinkKind.Socio, "Dados Abertos CNPJ SÓCIO" },
            { WebpageLink.LinkKind.SimplesMei, "Informações sobre o Simples Nacional/MEI" },
            { WebpageLink.LinkKind.Cnae, "Tabela de atributo CNAE" },
            { WebpageLink.LinkKind.MotivoSituacaoCadastral, "Tabela de motivo da situação cadastral" },
            { WebpageLink.LinkKind.Municipio, "Tabela de atributo Município" },
            { WebpageLink.LinkKind.NaturezaJuridica, "Tabela de atributo Natureza Jurídica" },
            { WebpageLink.LinkKind.QualificacaoDeSocio, "Tabela de atributo qualificação dos sócios" },
        };

        public static List<WebpageLink> LoadLinksFromPage()
        {
            return LoadLinksFromPage(Url);
        }

        public static List<WebpageLink> LoadLinksFromPage(string Url)
        {
            var result = new List<WebpageLink>();

            var web = new HtmlWeb();
            var page = web.Load(Url);

            const string dataExtracaoString = "Data da última extração:";
            DateTime dataUltimaExtracao = DateTime.Now;

            foreach (var node in page.DocumentNode.SelectNodes("//div"))
            {
                if (!string.IsNullOrEmpty(node.InnerText) && node.InnerText.StartsWith(dataExtracaoString))
                {
                    var data = node.InnerText.Replace(dataExtracaoString, "").Trim();
                    dataUltimaExtracao = DateTime.ParseExact(data, "dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR"));
                }
            }

            foreach (var node in page.DocumentNode.SelectNodes("//a"))
            {
                var innerText = node.InnerText.Replace((char)160, ' ');

                if (string.IsNullOrEmpty(innerText) || char.IsWhiteSpace(innerText[0]))
                    continue;

                WebpageLink.LinkKind? kind = null;
                foreach (var pair in Predicates)
                {
                    if (innerText.StartsWith(pair.Value))
                    {
                        kind = pair.Key;
                        break;
                    }
                }

                if (kind != null)
                {
                    var link = new WebpageLink { Url = node.Attributes["href"].Value, Title = innerText, Kind = kind.Value, UltimaExtracao = dataUltimaExtracao };
                    result.Add(link);
                } else
                {
                    continue;
                }
            }

            return result;
        }
    }
}
