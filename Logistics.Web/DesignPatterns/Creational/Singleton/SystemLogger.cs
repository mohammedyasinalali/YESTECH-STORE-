using System;
using System.IO;

namespace Logistics.Web.DesignPatterns.Creational.Singleton
{
    // 1. Singleton Pattern
    // Ensures only ONE instance of the logger exists system-wide.
    public sealed class SystemLogger
    {
        private static SystemLogger _instance;
        private static readonly object _lock = new object();
        private readonly string _logFilePath;

        // Private constructor prevents external instantiation
        private SystemLogger()
        {
            // We will save logs to a text file in the application directory
            _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "system_logs.txt");
        }

        // Global access point
        public static SystemLogger GetInstance()
        {
            if (_instance == null)
            {
                // Thread-safe singleton
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new SystemLogger();
                    }
                }
            }
            return _instance;
        }

        public void Log(string message, string userRole = "System")
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{userRole}] : {message}{Environment.NewLine}";
            
            // In a real app we'd use async, but keeping it simple for the pattern demo
            File.AppendAllText(_logFilePath, logEntry);
        }

        // Helper to read logs for the UI
        public string ReadAllLogs()
        {
            if (File.Exists(_logFilePath))
            {
                return File.ReadAllText(_logFilePath);
            }
            return "No logs yet.";
        }
    }
}
