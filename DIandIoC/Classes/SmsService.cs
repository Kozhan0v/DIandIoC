using DIandIoC.Interfaces;

namespace DIandIoC.Classes
{
    internal class SmsService : INotificationService
    {
        private ILogger _logger;

        public SmsService(ILogger logger)
        {
            _logger = logger;
        }

        public void Send(string message)
        {
            _logger.Log($"SMS готовится к отправке: {message}");

            if (message == string.Empty)
            {
                var ex = new Exception("Отправляемое сообщение пустое");

                _logger.LogError($"Ошибка отправки SMS: {ex.Message}");

                throw ex;
            }

            _logger.Log($"SMS отправляется: {message}");
            _logger.Log($"SMS успешно отправлено: {message}");
        }
    }
}
