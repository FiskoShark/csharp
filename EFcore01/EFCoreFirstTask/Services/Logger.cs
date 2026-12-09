using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace EFCoreFirstTask.Services
{
    internal static class Logger
    {
        public static void Log(string message)
        {
            string logMessage =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";

            string logPath = Path.Combine(
                AppContext.BaseDirectory,
                "app.log"
            );

            File.AppendAllText(
                logPath,
                logMessage + Environment.NewLine
            );

            Console.WriteLine($"Лог записано: {logPath}");
        }
    }
}


