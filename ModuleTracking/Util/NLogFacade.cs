using System;
using Microsoft.Practices.Prism.Logging;
using NLog;

namespace ModuleTracking.Util
{
    public class NLogFacade : ILoggerFacade
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public void Log(string message, Category category, Priority priority)
        {
            LogLevel logLevel;

            switch (category)
            {
                case Category.Debug:
                    logLevel = LogLevel.Debug;
                    break;
                case Category.Exception:
                    logLevel = LogLevel.Error;
                    break;
                case Category.Info:
                    logLevel = LogLevel.Info;
                    break;
                case Category.Warn:
                    logLevel = LogLevel.Warn;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(category), category, null);
            }
            
            Logger.Log(logLevel, message);
        }
    }
}
