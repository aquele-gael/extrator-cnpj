using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logging
{
    public class FileLogger : ILogger
    {
        public void Log(string Message, string Kind)
        {
            try
            {
                var dir = Path.Join(Environment.CurrentDirectory, "Logs");
                var path = Path.Join(dir, $"{DateTime.Now.ToShortDateString().Replace("/", "-")}-{Kind}.txt");
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                File.AppendAllText(path, Message + "\n");
            }
            catch { }
        }
    }
}
