using DomainLayer.Interfaces;

namespace DomainLayer.Models
{
    public class EventAnnouncement : IAnnouncement
    {
        public string Title { get; }
        public string Content { get; }

        public EventAnnouncement(string title, string content)
        {
            Title = title;
            Content = content;
        }

        public string GetAnnouncementType()
        {
            return "Etkinlik Duyurusu";
        }
    }
}