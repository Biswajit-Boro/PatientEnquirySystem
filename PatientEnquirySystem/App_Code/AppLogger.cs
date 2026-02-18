using System;
using System.IO;
using System.Web;

namespace PatientEnquirySystem
{
    public static class AppLogger
    {
        private static readonly object _sync = new object();

        public static void Info(string category, string message)
        {
            Write("INFO", category, message, null);
        }

        public static void Error(string category, string message, Exception ex)
        {
            Write("ERROR", category, message, ex);
        }

        private static void Write(string level, string category, string message, Exception ex)
        {
            try
            {
                var ctx = HttpContext.Current;
                var basePath = ctx != null
                    ? ctx.Server.MapPath("~/App_Data")
                    : AppDomain.CurrentDomain.BaseDirectory;

                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);

                var path = Path.Combine(basePath, "application.log");
                var line =
                    $"[{DateTime.UtcNow:O}] [{level}] [{category}] {message}" +
                    (ex == null ? "" : $" | EX: {ex}") +
                    Environment.NewLine;

                lock (_sync)
                {
                    File.AppendAllText(path, line);
                }
            }
            catch
            {
                // Never break business flow because logging failed.
            }
        }
    }
}
