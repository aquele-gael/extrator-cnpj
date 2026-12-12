using Archiving;

using Domain;
using Domain.Entities;
using Domain.Repository;

using Logging;

using Microsoft.Extensions.Configuration;

using Repository.PostgreSQL;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public sealed class EntityImporter
    {
        private const int NumOfEntitiesPerLoop = 1_000;

        private readonly IEnumerable<string> files;
        private readonly string basePath;
        private readonly IEntityRepository repository;
        private readonly ILastUpdatedRepository lastUpdated;
        private readonly ILogger logger;
        private readonly StringBuilder insertBuilder = new();
        private readonly EntitySchema schema;
        private readonly bool isEstabelecimento;
        private readonly bool resume;
        private StreamReader? reader;
        private int cacheSize = 0;

        public int Total { get; private set; }
        public int Processed { get; private set; }
        public int Error { get; private set; }
        public string CurrentFile { get; private set; } = "";
        public Thread? Thread { get; private set; }

        public EntityImporter(IConfiguration configuration, string entityName, string basePath, IEnumerable<string> targetFiles, ILogger logger, bool resume)
        {
            schema = EntitySchema.BuildSchema(entityName);
            repository = new EntityRepository(configuration, resume, schema, new FileLogger());
            lastUpdated = new LastUpdatedRepository(configuration);
            files = targetFiles;

            CurrentFile = "Standby";
            isEstabelecimento = entityName.ToLower() == "estabelecimento";
            this.logger = logger;
            this.resume = resume;
            this.basePath = basePath;
        }

        private static void ExtractFile(string file)
        {
            var zip = $"{file}.zip";
            if (!File.Exists(zip))
            {
                throw new Exception("ZIP does not exist");
            }

            var extract = new ZipExtractService(zip);
            extract.ExtractFirstFile(new FileInfo(file).Name);
        }

        private void OpenFile(string file)
        {
            var info = new FileInfo(file);

            CurrentFile = info.Name;

            Total += File.ReadLines(file).Count();

            if (reader != null)
            {
                reader.Close();
            }

            reader = new StreamReader(File.OpenRead(file), Encoding.Latin1);
        }

        private void DoWork()
        {
            foreach (var file in files)
            {
                if (resume && lastUpdated.IsFileUpToDate(file))
                    continue;

                try
                {
                    var path = Path.Join(basePath, file);

                    if (!File.Exists($"{path}.zip"))
                    {
                        Console.WriteLine($"Ignoring file {file}");
                        continue;
                    }

                    ExtractFile(path);
                    OpenFile(path);

                    if (reader == null)
                        continue;

                    string line;
                    while (!reader.EndOfStream)
                    {
                        line = reader.ReadLine() ?? string.Empty;
                        Processed += 1;

                        var fields = CsvParser.BreakLine(line);
                        if (isEstabelecimento && SkipEstabelecimento(line, fields))
                        {
                            continue;
                        }

                        if (cacheSize > 0)
                        {
                            insertBuilder.Append(',');
                        }

                        // Adicionar linha para INSERT no banco de dados
                        TransformAndAppendLine(line, fields, insertBuilder);

                        WriteToDbIfNecessary(NumOfEntitiesPerLoop);
                    }

                    // Write anything if exists on the buffer
                    WriteToDbIfNecessary(0);

                    lastUpdated.SaveFile(file);
                }
                catch (Exception e)
                {
                    logger.Log(e.Message + "\n" + e.StackTrace, "EntityImporter");
                }
            }
        }

        private void WriteToDbIfNecessary(int target)
        {
            if (cacheSize > target)
            {
                FlushInsert();
                cacheSize = 0;
            }
        }

        private void FlushInsert()
        {
            if (insertBuilder.Length == 0)
                return;

            repository.InsertMultiple(insertBuilder.ToString());
            insertBuilder.Clear();
        }

        private bool SkipEstabelecimento(ReadOnlySpan<char> source, List<CsvParser.Node> nodes)
        {
            var idxUf = schema.Properties.IndexOf(nameof(Estabelecimento.Uf));
            var idxSituacao = schema.Properties.IndexOf(nameof(Estabelecimento.SituacaoCadastral));

            return CsvParser.GetField(source, nodes[idxUf]).Equals("EX", StringComparison.InvariantCulture) || !CsvParser.GetField(source, nodes[idxSituacao]).Equals("02", StringComparison.InvariantCulture);
        }

        public void TransformAndAppendLine(ReadOnlySpan<char> source, List<CsvParser.Node> fields, StringBuilder builder)
        {
            if (source.Contains(Convert.ToChar(0)))
            {
                source = source.ToString().Replace(Convert.ToChar(0), ' ').AsSpan();
            }

            builder.Append('(');

            for (int index = 0; index < fields.Count && index < schema.Types.Count; index++)
            {
                if (index > 0)
                {
                    builder.Append(',');
                }
                CsvParser.PushColumnValue(source, fields[index], index, builder, schema);
            }

            builder.Append(')');

            cacheSize += 1;
        }

        public void Start()
        {
            if (Thread != null)
            {
                throw new InvalidOperationException("Thread is already running");
            }

            Thread = new Thread(DoWork);
            Thread.Start();
        }
    }
}
