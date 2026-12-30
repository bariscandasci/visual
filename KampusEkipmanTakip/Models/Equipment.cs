namespace KampusEkipmanTakip.Models
{
    /// <summary>
    /// Kulübe ait ödünç verilebilir ekipmanları temsil eder.
    /// </summary>
    public class Equipment : BaseEntity
    {
        public string EquipmentName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty; // JOIN sorgularında gösterim için
        public string Condition { get; set; } = "İyi"; // Yeni, İyi, Orta, Bakımda
        public bool IsAvailable { get; set; } = true;
        public decimal DailyFee { get; set; } // Günlük sembolik katkı payı / ücret (TL)

        public override string GetSummary()
        {
            string durum = IsAvailable ? "Müsait" : "Ödünçte";
            return $"{EquipmentName} - {durum} ({DailyFee:N2} TL/gün)";
        }
    }
}
