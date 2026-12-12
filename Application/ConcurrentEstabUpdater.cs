using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Repository;

using Logging;

namespace Application
{
    public class ConcurrentEstabUpdater
    {
        private const int AmountPerRead = 1_000;
        private readonly IEstabelecimentoMaintenanceRepository repository;
        private readonly List<Task> runningTasks = new();
        private readonly ILogger logger;
        private readonly Action<IEnumerable<Estabelecimento>> action;
        private readonly Func<IEstabelecimentoMaintenanceRepository, int, IEnumerable<Estabelecimento>> reader;
        private readonly Action<IEstabelecimentoMaintenanceRepository, IEnumerable<Estabelecimento>> update;
        private IEnumerable<Estabelecimento> buffer;

        public ConcurrentEstabUpdater(IEstabelecimentoMaintenanceRepository repository, ILogger logger, Action<IEnumerable<Estabelecimento>> action, Func<IEstabelecimentoMaintenanceRepository, int, IEnumerable<Estabelecimento>> reader, Action<IEstabelecimentoMaintenanceRepository, IEnumerable<Estabelecimento>> update)
        {
            this.logger = logger;

            buffer = new List<Estabelecimento>();
            this.repository = repository;
            this.action = action;
            this.reader = reader;
            this.update = update;
        }

        private bool Loop()
        {
            try
            {
                buffer = reader(repository, AmountPerRead);

                if (!buffer.Any())
                    return false;

                runningTasks.Clear();

                for (int i = 0; i < 10; i++)
                {
                    var arg = buffer.Skip(100 * i).Take(100);
                    runningTasks.Add(Task.Run(() => action(arg)));
                }

                Task.WaitAll(runningTasks.ToArray());
                update(repository, buffer);
                return true;
            }
            catch (Exception e)
            {
                logger.Log($"{e.Message}\n{e.StackTrace}", "Concurrent Estabelecimento Updater");
                Console.WriteLine($"{e.Message}\n{e.StackTrace}");
                return false;
            }
        }

        public void DoWork()
        {
            try
            {
                int times = 0;
                while (Loop() && times < 5)
                {
                    times += 1;
                }
            }
            catch (Exception e)
            {
                logger.Log($"{e.Message}\n{e.StackTrace}", "Concurrent Estabelecimento Updater");
                Console.WriteLine($"{e.Message}\n{e.StackTrace}");
            }
        }
    }
}
