namespace DIandIoC.Interfaces
{
    internal interface ILogger
    {
        void Log(string message);
        void LogError(string message);
    }
}
