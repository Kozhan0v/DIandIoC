using DIandIoC.Interfaces;

namespace DIandIoC.Classes
{
    internal class NotificationSender
    {
        private INotificationService _notificationService;
        private ILogger _logger;

        public NotificationSender(INotificationService notificationService, ILogger logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        public void Send(string message)
        {
            try
            {
                
            }
        }
    }
}
