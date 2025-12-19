using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Lab3.Models
{
    public class Medicine
    {
        public long MedicineId { get; set; }
        public int MedicineCode { get; set; } // код лекарства
        public required string MedicineName { get; set; } // название лекарства
        public DateTime ManufactureDate { get; set; } // дата изготовления
        public DateTime ExpirationDate { get; set; } // срок годности
        public int PackageCount { get; set; } // количество упаковок
        public int PharmacyNumber { get; set; } // номер аптеки
        [Column(TypeName = "decimal(8,2)")]
        public decimal Cost { get; set; } // стоимость лекарств
    }
}

