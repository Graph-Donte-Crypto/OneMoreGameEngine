using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteEngine.Presets
{
    


    public enum LogType
    {
        Critical,
        Error,
        Warning,
        Information,
        Debug
    }
    public interface ILogger
    {
        public void Log(LogType logType, string message);
    }

    public static class ILoggerExt
    {
        public static void Log<T>(this T logger, LogType logType, Exception e, string? message = null)
            where T : ILogger
        {
            StringBuilder sb = new StringBuilder();
            if (message is not null)
                sb.Append(message);
            if (e is not null)
                sb.Append(e.ToString());
            if (sb.Length == 0)
                sb.Append("EMPTY LOG");
            logger.Log(logType, sb.ToString());
        }
    }
}
