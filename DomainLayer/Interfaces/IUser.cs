namespace DomainLayer.Interfaces
{
    public interface IUser : IObserver
    {
        string Name { get; }
        string Role { get; } // Örn: Öğrenci, Öğretmen
    }
}