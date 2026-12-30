namespace KampusEkipmanTakip.Models
{
    /// <summary>
    /// Ekipman kategorilerini temsil eder (Örn: Kamera, Kamp, Ses Sistemi).
    /// </summary>
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; } = string.Empty;

        public override string GetSummary()
        {
            return CategoryName;
        }
    }
}
