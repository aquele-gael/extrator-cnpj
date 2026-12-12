using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebScraping
{
    public class WebpageLink
    {
        public string Url { get; set; } = "";
        public string Title { get; set; } = "";
        public LinkKind Kind { get; set; }
        public DateTime UltimaExtracao { get; set; }

        public enum LinkKind
        {
            Empresa,
            Estabelecimento,
            Socio,
            SimplesMei,
            Cnae,
            MotivoSituacaoCadastral,
            Municipio,
            NaturezaJuridica,
            QualificacaoDeSocio
        }
    }
}
