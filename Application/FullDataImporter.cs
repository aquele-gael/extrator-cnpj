using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Archiving;

using Logging;

using Microsoft.Extensions.Configuration;

using Repository.PostgreSQL;

using WebScraping;

namespace Application
{
    public class FullDataImporter
    {
        private static readonly string DefaultPath = Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "tempReceita");

        private class Parameters
        {
            public string FilesPath { get; set; } = "";
            public bool NewSchema { get; set; }
        }

        private static void PrintProgress(EntityImporter importer)
        {
            if (importer.CurrentFile != "Standby")
            {
                Console.WriteLine($"{importer.CurrentFile} : {importer.Processed:N0} of {importer.Total:N0}, {importer.Error} errors");
            }
        }

        private static Parameters ReadParameters(IConfiguration config)
        {
            var parameters = new Parameters();

            if (!string.IsNullOrEmpty(config["downloadPath"]))
            {
                parameters.FilesPath = config["downloadPath"];
            }
            else
            {
                Console.Write($"Caminho selecionado: [{DefaultPath}]");
                parameters.FilesPath = Console.ReadLine() ?? "";
            }

            if (string.IsNullOrEmpty(parameters.FilesPath))
            {
                parameters.FilesPath = DefaultPath;
            }

            if (!Directory.Exists(parameters.FilesPath))
            {
                Directory.CreateDirectory(parameters.FilesPath);
            }

            Console.Write("Resumir ultimo update? S/N: ");
            parameters.NewSchema = Console.ReadLine() == "N";

            return parameters;
        }

        private static EntityImporter Process(IEnumerable<ImportFile> links, Parameters parameters, IConfiguration configuration)
        {
            var name = Enum.GetName(links.First().Kind) ?? "";

            var files = links.Select(l => l.Name).ToList();

            var importer = new EntityImporter(configuration, name, parameters.FilesPath, files, new FileLogger(), !parameters.NewSchema);

            return importer;
        }

        public static void Import()
        {
            var clock = new Stopwatch();
            clock.Start();

            var config = ConfigurationHelper.BuildConfigFile();
            var parameters = ReadParameters(config);
            var printWorkers = (IEnumerable<EntityImporter> workers) =>
            {
                Console.Clear();
                Console.WriteLine($"Tempo total: {clock.Elapsed:.hh\\:mm\\:ss}");

                foreach (var importer in workers)
                {
                    PrintProgress(importer);
                }
            };

            Console.WriteLine("Obtendo arquivos para importação...");
            var files = ImportFilesList.ListImportFiles(parameters.FilesPath);

            var repo = new BaseRepository(config);

            if (parameters.NewSchema)
            {
                repo.BeginSchemaMigration();
            }

            var workers = files.GroupBy(l => l.Kind).Select(g => Process(g, parameters, config)).ToList();

            do
            {
                printWorkers(workers);
                Thread.Sleep(500);
            }
            while (workers.Any(i => i.Thread != null && i.Thread.IsAlive));

            Console.WriteLine("\nExecutando scripts finais de importação...");
            try
            {
                repo.EndSchemaMigration();
            }
            catch { }
            clock.Stop();

            Console.WriteLine($"Tempo total: {clock.Elapsed:.hh\\:mm\\:ss}");

            Console.WriteLine("Finalizado");
        }
    }
}
