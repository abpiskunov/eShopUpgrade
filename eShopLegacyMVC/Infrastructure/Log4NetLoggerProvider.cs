using log4net;
using log4net.Core;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using Microsoft.Extensions.Logging;
using System;

namespace eShopLegacyMVC.Infrastructure
{
    // Bridges Microsoft.Extensions.Logging into log4net so framework and app logs share log4Net.xml.
    public class Log4NetLoggerProvider : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new Log4NetLogger(LogManager.GetLogger(typeof(Log4NetLoggerProvider).Assembly, categoryName));

        public void Dispose()
        {
        }

        private class Log4NetLogger : ILogger
        {
            private readonly log4net.ILog log;

            public Log4NetLogger(log4net.ILog log)
            {
                this.log = log;
            }

            public IDisposable BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => logLevel switch
            {
                LogLevel.Trace => log.Logger.IsEnabledFor(Level.Trace),
                LogLevel.Debug => log.IsDebugEnabled,
                LogLevel.Information => log.IsInfoEnabled,
                LogLevel.Warning => log.IsWarnEnabled,
                LogLevel.Error => log.IsErrorEnabled,
                LogLevel.Critical => log.IsFatalEnabled,
                _ => false
            };

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                if (!IsEnabled(logLevel))
                {
                    return;
                }

                var message = formatter(state, exception);
                switch (logLevel)
                {
                    case LogLevel.Trace:
                    case LogLevel.Debug:
                        log.Debug(message, exception);
                        break;
                    case LogLevel.Information:
                        log.Info(message, exception);
                        break;
                    case LogLevel.Warning:
                        log.Warn(message, exception);
                        break;
                    case LogLevel.Error:
                        log.Error(message, exception);
                        break;
                    case LogLevel.Critical:
                        log.Fatal(message, exception);
                        break;
                }
            }
        }
    }
}
