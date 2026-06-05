using System;
using System.Collections.Generic;
using DomainLayer.Interfaces;

namespace ApplicationLayer.Observer
{
    // ISubject arayüzünü uygulayarak "Duyuru Yapan" rolünü üstlenir
    public class AnnouncementPublisher : ISubject
    {
        // Gözlemcileri (Kullanıcıları) tutacağımız liste
        private List<IObserver> _observers = new List<IObserver>();

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        // Yeni duyuru geldiğinde herkesi tek tek uyarır
        public void Notify(IAnnouncement announcement)
        {
            Console.WriteLine($"\n--- YENİ SİSTEM DUYURUSU: {announcement.Title} ---");
            Console.WriteLine($"İçerik: {announcement.Content}");
            Console.WriteLine("--------------------------------------------------");

            foreach (var observer in _observers)
            {
                observer.Update(announcement);
            }
        }
    }
}