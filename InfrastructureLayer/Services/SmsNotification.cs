using System;
using DomainLayer.Interfaces;

namespace InfrastructureLayer.Services
{
    public class SmsNotification : INotification
    {
        public void Send(string message, IUser user)
        {
            Console.WriteLine($"[SMS SERVİSİ] {user.Name} kullanıcısına SMS iletildi. Mesaj: {message}");
        }
    }
}