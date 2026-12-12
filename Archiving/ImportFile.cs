using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archiving
{
    public class ImportFile
    {
        public string Name { get; set; } = "";
        public string Path { get; set; } = "";
        public FileKind Kind { get; set; }

        public enum FileKind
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

        private static Dictionary<string, FileKind> Kinds = new Dictionary<string, FileKind>
        {
            { "empresas", FileKind.Empresa },
            { "estabelecimentos", FileKind.Estabelecimento },
            { "socios", FileKind.Socio },
            { "simples", FileKind.SimplesMei },
            { "cnaes", FileKind.Cnae },
            { "motivos", FileKind.MotivoSituacaoCadastral },
            { "municipios", FileKind.Municipio },
            { "naturezas", FileKind.NaturezaJuridica },
            { "qualificacoes", FileKind.QualificacaoDeSocio }
        };

        public static FileKind? NameToKind(string name)
        {
            if (Kinds.TryGetValue(name.ToLower(), out var res))
            {
                return res;
            }

            return null;
        }
    }
}
