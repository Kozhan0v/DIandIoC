using DIandIoC.Interfaces;

namespace DIandIoC.Classes
{
    internal class FileLogger : ILogger
    {
        private string _filePath;
        private StreamWriter _writer;

        public FileLogger()
        {
            _filePath = $"Logs/log_{DateTime.Now}.txt";
            _writer = new StreamWriter(_filePath);
            File.AppendAllText(_filePath, $"Логирование началось. {DateTime.Now}");
        }

        public void Log(string message)
        {
            File.AppendAllText( _filePath, $"{DateTime.Now}. [INFO] : {message}");
        }

        public void LogError(string message)
        {
            File.AppendAllText(_filePath, $"{DateTime.Now}. [ERROR] : {message}");
        }
    }
}
