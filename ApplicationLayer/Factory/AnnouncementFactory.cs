using System;
using DomainLayer.Interfaces;
using DomainLayer.Models;

namespace ApplicationLayer.Factory
{
    public class AnnouncementFactory
    {
        // Gelen tipe göre doğru duyuru nesnesini üreten "Fabrika" metodu
        public static IAnnouncement CreateAnnouncement(string type, string title, string content)
        {
            switch (type.ToLower())
            {
                case "sınav":
                case "sinav":
                    return new ExamAnnouncement(title, content);
                case "etkinlik":
                    return new EventAnnouncement(title, content);
                default:
                    throw new ArgumentException("Bilinmeyen duyuru tipi! Lütfen geçerli bir tip girin.");
            }
        }
    }
}