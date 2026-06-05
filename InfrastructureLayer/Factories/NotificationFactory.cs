using System;
using DomainLayer.Interfaces;
using InfrastructureLayer.Services;

namespace InfrastructureLayer.Factories
{
    public class NotificationFactory
    {
        // İstenen bildirim türüne göre uygun servisi üreten fabrika metodu
        public static INotification CreateNotification(string type)
        {
            switch (type.ToLower())
            {
                case "email":
                case "e-posta":
                    return new EmailNotification();
                case "sms":
                    return new SmsNotification();
                default:
                    throw new ArgumentException("Bilinmeyen bildirim tipi!");
            }
        }
    }
}