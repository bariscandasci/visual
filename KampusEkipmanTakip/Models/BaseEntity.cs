namespace KampusEkipmanTakip.Models
{
    /// <summary>
    /// Tüm model sınıflarının türetildiği temel sınıf (Inheritance - Kalıtım örneği).
    /// Ortak Id ve CreatedAt özelliklerini içerir.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Polimorfizm (Polymorphism) örneği: Alt sınıflar bu metodu ezebilir (override)
        public virtual string GetSummary()
        {
            return $"Kayıt #{Id}";
        }
    }
}
