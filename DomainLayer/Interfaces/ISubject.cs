using System.Collections.Generic;

namespace DomainLayer.Interfaces
{
    // Duyuruyu yayınlayan ve gözlemcileri yöneten mekanizmanın şablonu
    public interface ISubject
    {
        void Attach(IObserver observer); // Sisteme yeni bir kullanıcı ekle
        void Detach(IObserver observer); // Kullanıcıyı sistemden çıkar
        void Notify(IAnnouncement announcement); // Herkese duyuruyu gönder
    }
}