using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Archiving
{
    public static class ImportFilesList
    {
        private static ImportFile? FromInfo(FileInfo info)
        {
            var filename = info.Name[..info.Name.IndexOf('.')];
            string name;
            var match = new Regex("\\d").Match(filename);
            if (match.Success)
            {
                name = filename.Replace(match.Value, "");
            } else
            {
                name = filename;
            }
            var kind = ImportFile.NameToKind(name);

            if (kind != null)
            {
                return new ImportFile
                {
                    Path = info.FullName,
                    Name = filename,
                    Kind = kind ?? throw new Exception("")
                };
            }

            return null;
        }

        public static IEnumerable<ImportFile> ListImportFiles(string dir)
        {
            return new DirectoryInfo(dir).EnumerateFiles()
                .Where(f => f.Extension == ".zip")
                .Select(f => FromInfo(f))
                .Where(f => f != null)
                .Select(f => f ?? throw new Exception());
        }
    }
}
