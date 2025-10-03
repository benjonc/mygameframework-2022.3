namespace MyGameFK.Debug
{
    /// <summary>
    /// 日志等级
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 不开启日志
        /// </summary>
        NONE = 0,
        /// <summary>
        /// 开启日志
        /// </summary>
        INFO,
        /// <summary>
        /// 只打印警告以及错误
        /// </summary>
        WARNING,
        /// <summary>
        /// 只打印错误
        /// </summary>
        ERROR
    }
}
