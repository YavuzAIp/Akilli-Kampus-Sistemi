namespace DomainLayer.Interfaces
{
    // Bildirimi (duyuruyu) alacak olan kişilerin (Öğrenci, Öğretmen) şablonu
    public interface IObserver
    {
        void Update(IAnnouncement announcement);
    }
}