using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Lab3.Models
{
    public class Pharmacy
    {
        public long PharmacyId { get; set; }
        public int MedicineCode { get; set; } // код лекарства (ключевое поле)
        public required string MedicineName { get; set; } // название лекарства
        [Column(TypeName = "decimal(8,2)")]
        public decimal PricePerUnit { get; set; } // цена за единицу
    }
}

