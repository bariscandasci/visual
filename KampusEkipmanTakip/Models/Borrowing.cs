namespace KampusEkipmanTakip.Models
{
    /// <summary>
    /// Öğrencilere verilen ekipman ödünç kayıtlarını temsil eder.
    /// </summary>
    public class Borrowing : BaseEntity
    {
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty; // JOIN ile gösterim
        public string BorrowerName { get; set; } = string.Empty;
        public string BorrowerPhone { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; } = DateTime.Today;
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(3);
        public bool IsReturned { get; set; } = false;
        public decimal TotalCost { get; set; }
        public int CreatedByUserId { get; set; }
        public string CreatedByUsername { get; set; } = string.Empty;

        public override string GetSummary()
        {
            return $"{EquipmentName} -> {BorrowerName} ({(IsReturned ? "İade Edildi" : "Ödünçte")})";
        }
    }
}
