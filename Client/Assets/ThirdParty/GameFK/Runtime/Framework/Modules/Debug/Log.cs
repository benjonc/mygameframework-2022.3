using System;
using System.Diagnostics;
using MyGameFK.Core;

namespace MyGameFK.Debug
{
    /// <summary>
    /// 日志类
    /// </summary>
    public static class Log
    {
        /// <summary>
        /// 普通打印
        /// </summary>
        /// <param name="content"></param>
        [Conditional("LOG_ENABLE")]
        public static void Info(string content)
        {
            if (GameFKConfig.LogLv < LogLevel.INFO) return;

            UnityEngine.Debug.Log(INFOPREFIX + content);
        }

        /// <summary>
        /// 警告打印
        /// </summary>
        /// <param name="content"></param>
        [Conditional("LOG_ENABLE")]
        public static void Warning(string content)
        {
            if (GameFKConfig.LogLv == LogLevel.NONE || GameFKConfig.LogLv > LogLevel.WARNING) return;

            UnityEngine.Debug.LogWarning(WARNINGPREFIX + content);
        }

        /// <summary>
        /// 错误打印
        /// </summary>
        /// <param name="content"></param>
        [Conditional("LOG_ENABLE")]
        public static void Error(string content)
        {
            if (GameFKConfig.LogLv == LogLevel.NONE) return;

            UnityEngine.Debug.LogError(ERROPREFIX + content);
        }

        [Conditional("LOG_ENABLE")]
        public static void Exception(Exception exception)
        {
            if (GameFKConfig.LogLv == LogLevel.NONE) return;
            
            UnityEngine.Debug.LogException(exception);
        }


        public static void Begin()
        {
            _stopwatch ??= Stopwatch.StartNew();
            _stopwatch.Restart();
        }

        public static void End(string info = "")
        {
            if (_stopwatch == null)
            {
                // TODO:
                return;
            }
            
            _stopwatch.Stop();

            var newInfo = $"执行时间: {_stopwatch.ElapsedTicks} ticks | {_stopwatch.ElapsedMilliseconds} ms | {_stopwatch.Elapsed.TotalSeconds:F6}秒 \n {info}";
            UnityEngine.Debug.Log(newInfo);
        }

        private static Stopwatch _stopwatch;

        private const string INFOPREFIX = "<b><color=cyan>[日志.Info]</color></b> ";
        private const string ERROPREFIX = "<b><color=red>[日志.Error]</color></b> ";
        private const string WARNINGPREFIX = "<b><color=yellow>[日志.Warning]</color></b> ";
    }
}
