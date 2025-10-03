using System;

namespace MyGameFK.Debug
{
    public class MyLog : ILog
    {
        public MyLog(string module)
        {
            _moduleName  = module;
        }

        public void Info(string message)
        {
            message = NewMessage(message);
            Log.Info(message);
        }

        public void Warning(string message)
        {
            message = NewMessage(message);
            Log.Warning(message);
        }
        
        public void Error(string message)
        {
            message = NewMessage(message);
            Log.Error(message);
        }

        public void Exception(Exception exception)
        {
            Log.Exception(exception);
        }

        private string NewMessage(string message)
        {
            var msg = $"Module:{_moduleName}, {message}";
            return msg;
        }

        private string _moduleName;
    }
}