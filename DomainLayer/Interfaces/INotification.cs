namespace DomainLayer.Interfaces
{
    public interface INotification
    {
        // Gelen mesajı, belirtilen kullanıcıya gönderme şablonu
        void Send(string message, IUser user);
    }
}