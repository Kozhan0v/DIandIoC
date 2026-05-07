using DIandIoC.Interfaces;

namespace DIandIoC.Classes
{
    internal class EmailService : INotificationService
    {
        private ILogger _logger;

        public EmailService(ILogger logger)
        {
            _logger = logger;
        }

        public void Send(string message)
        {
            _logger.Log($"Email готовится к отправке: {message}");

            if (message == string.Empty)
            {
                var ex = new Exception("Отправляемое сообщение пустое");

                _logger.LogError($"Ошибка отправки Email: {ex.Message}");

                throw ex;
            }

            _logger.Log($"Email отправляется: {message}");
            _logger.Log($"Email успешно отправлено: {message}");
        }
    }
}
