using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archiving
{
    public sealed class ZipExtractService : IDisposable
    {
        private readonly string Filename;
        private readonly DirectoryInfo? ContainingDir;
        private readonly ZipArchive Archive;

        public ZipExtractService(string Filename)
        {
            this.Filename = Filename;
            ContainingDir = new FileInfo(Filename).Directory;
            Archive = ZipFile.OpenRead(Filename);
        }

        /// <summary>
        /// Extracts the first file in the zip archive and returns the final path
        /// </summary>
        /// <param name="DestFilename">Name of the output file after extraction</param>
        /// <returns>Full path to the extracted file</returns>
        /// <exception cref="FileNotFoundException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public string ExtractFirstFile(string DestFilename)
        {
            var folder = ContainingDir?.FullName ?? throw new FileNotFoundException(Filename);

            if (Archive == null || !Archive.Entries.Any())
            {
                throw new InvalidOperationException("Zip file is empty or corrupted");
            }

            var finalPath = Path.Join(folder, DestFilename);
            if (File.Exists(finalPath))
            {
                File.Delete(finalPath);
            }

            var entry = Archive.Entries.First();
            entry.ExtractToFile(finalPath);

            return finalPath;
        }

        public void Dispose()
        {
            if (Archive != null)
            {
                Archive.Dispose();
            }
        }
    }
}
