using System;
using DomainLayer.Interfaces;

namespace DomainLayer.Models
{
    // Öğrenci sınıfı IUser kontratına uyar, dolayısıyla dolaylı olarak bir IObserver'dır
    public class Student : IUser
    {
        public string Name { get; }
        public string Role => "Öğrenci";

        public Student(string name)
        {
            Name = name;
        }

        // Observer pattern gereği yeni duyuru yayınlandığında tetiklenecek metot
        public void Update(IAnnouncement announcement)
        {
            // İlerleyen adımlarda burayı NotificationCenter ve Factory ile daha da canlandıracağız
            Console.WriteLine($"[Bildirim Merkezinden Öğrenciye Akış] {Name} için bildirim hazır!");
        }
    }
}