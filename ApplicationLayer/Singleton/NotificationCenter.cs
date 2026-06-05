using System;
using DomainLayer.Interfaces;

namespace ApplicationLayer.Singleton
{
    // Sistem genelinde tek bir nesnesi (instance) olacak sınıf
    public class NotificationCenter
    {
        private static NotificationCenter? _instance;
        private static readonly object _lock = new object();

        // Constructor private yapılarak dışarıdan "new" ile oluşturulması engellenir
        private NotificationCenter() { }

        // Sınıfın tekil örneğine (instance) erişim noktası
        public static NotificationCenter Instance
        {
            get
            {
                lock (_lock) // Thread-safe (Çoklu işlemlerde güvenli) olması için
                {
                    if (_instance == null)
                    {
                        _instance = new NotificationCenter();
                    }
                    return _instance;
                }
            }
        }

        // Bildirimi yönlendiren ana metot
        public void RouteNotification(string message, IUser user, INotification notificationMethod)
        {
            notificationMethod.Send(message, user);
        }
    }
}