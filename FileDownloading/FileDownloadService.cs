using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Threading.Tasks;

namespace FileDownloading
{
    public class FileDownloadService
    {
        private readonly string BasePath;
        private readonly bool ReplaceIfExists;

        public FileDownloadService(string BasePath, bool replaceIfExists = true)
        {
            this.BasePath = BasePath;
            ReplaceIfExists = replaceIfExists;
        }

        public string DownloadFileWithProgress(string Url, string DestName)
        {
            var destPath = Path.Join(BasePath, DestName);
            
            if (!File.Exists(destPath))
            {
                throw new Exception($"Não foi possível encontrar o arquivo {DestName}");
            }

            Console.WriteLine($"Ignorando arquivo {DestName} já existente...");
            return destPath;
        }
    }
}
