namespace KampusEkipmanTakip.Models
{
    /// <summary>
    /// Sisteme giriş yapan kullanıcıları temsil eder.
    /// Role alanı "Admin" (Kulüp Başkanı) veya "Staff" (Görevli) olabilir.
    /// </summary>
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Staff"; // "Admin" veya "Staff"

        public override string GetSummary()
        {
            return $"{FullName} ({Role})";
        }
    }
}
