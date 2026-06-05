namespace DomainLayer.Interfaces
{
    public interface IAnnouncement
    {
        string Title { get; }
        string Content { get; }
        string GetAnnouncementType(); // Örn: "Sınav Duyurusu", "Etkinlik Duyurusu"
    }
}