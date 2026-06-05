using System;
using DomainLayer.Interfaces;

namespace DomainLayer.Models
{
    public class Teacher : IUser
    {
        public string Name { get; }
        public string Role => "Öğretmen";

        public Teacher(string name)
        {
            Name = name;
        }

        public void Update(IAnnouncement announcement)
        {
            Console.WriteLine($"[Bildirim Merkezinden Akademisyene Akış] {Name} Hocam için bildirim hazır!");
        }
    }
}