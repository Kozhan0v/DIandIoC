using DIandIoC.Interfaces;

namespace DIandIoC.Classes
{
    internal class PushNotitficationService : INotificationService
    {
        private ILogger _logger;

        public PushNotitficationService(ILogger logger)
        {
            _logger = logger;
        }

        public void Send(string message)
        {
            _logger.Log($"Push notification готовится к отправке: {message}");

            if (message == string.Empty)
            {
                var ex = new Exception("Отправляемое сообщение пустое");

                _logger.LogError($"Ошибка отправки push notification: {ex.Message}");

                throw ex;
            }

            _logger.Log($"Push notification отправляется: {message}");
            _logger.Log($"Push notification успешно отправлено: {message}");
        }
    }
}
