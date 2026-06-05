using System;
using DomainLayer.Interfaces;

namespace InfrastructureLayer.Services
{
    public class EmailNotification : INotification
    {
        public void Send(string message, IUser user)
        {
            Console.WriteLine($"[E-POSTA SERVİSİ] Sayın {user.Name} ({user.Role}), yeni mesajınız var: {message}");
        }
    }
}