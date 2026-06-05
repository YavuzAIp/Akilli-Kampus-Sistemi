using DomainLayer.Interfaces;

namespace DomainLayer.Models
{
    public class ExamAnnouncement : IAnnouncement
    {
        public string Title { get; }
        public string Content { get; }

        public ExamAnnouncement(string title, string content)
        {
            Title = title;
            Content = content;
        }

        public string GetAnnouncementType()
        {
            return "Sınav Duyurusu";
        }
    }
}