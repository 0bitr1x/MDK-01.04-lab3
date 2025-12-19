using Microsoft.EntityFrameworkCore;

namespace Lab3.Models
{
    public static class SeedData
    {
        public static void SeedDatabase(DataContext context)
        {
            context.Database.Migrate();
            if (context.Pharmacies.Count() == 0 && context.Medicines.Count() == 0)
            {
                // Создаем 7 аптек
                var pharmacies = new List<Pharmacy>
                {
                    new Pharmacy { MedicineCode = 101, MedicineName = "Аспирин", PricePerUnit = 150.50m },
                    new Pharmacy { MedicineCode = 102, MedicineName = "Парацетамол", PricePerUnit = 120.00m },
                    new Pharmacy { MedicineCode = 103, MedicineName = "Ибупрофен", PricePerUnit = 180.75m },
                    new Pharmacy { MedicineCode = 104, MedicineName = "Амоксициллин", PricePerUnit = 250.00m },
                    new Pharmacy { MedicineCode = 105, MedicineName = "Лоратадин", PricePerUnit = 95.50m },
                    new Pharmacy { MedicineCode = 106, MedicineName = "Омепразол", PricePerUnit = 200.25m },
                    new Pharmacy { MedicineCode = 107, MedicineName = "Метформин", PricePerUnit = 175.00m }
                };

                context.Pharmacies.AddRange(pharmacies);
                context.SaveChanges();

                // Создаем 15 лекарств
                var now = DateTime.Now;
                var medicines = new List<Medicine>
                {
                    // Лекарства с разными датами изготовления (7 разных значений)
                    new Medicine { MedicineCode = 101, MedicineName = "Аспирин", ManufactureDate = now.AddMonths(-12), ExpirationDate = now.AddMonths(12), PackageCount = 10, PharmacyNumber = 1, Cost = 1505.00m },
                    new Medicine { MedicineCode = 102, MedicineName = "Парацетамол", ManufactureDate = now.AddMonths(-10), ExpirationDate = now.AddMonths(14), PackageCount = 15, PharmacyNumber = 2, Cost = 1800.00m },
                    new Medicine { MedicineCode = 103, MedicineName = "Ибупрофен", ManufactureDate = now.AddMonths(-8), ExpirationDate = now.AddMonths(16), PackageCount = 20, PharmacyNumber = 3, Cost = 3615.00m },
                    new Medicine { MedicineCode = 104, MedicineName = "Амоксициллин", ManufactureDate = now.AddMonths(-6), ExpirationDate = now.AddMonths(18), PackageCount = 25, PharmacyNumber = 4, Cost = 6250.00m },
                    new Medicine { MedicineCode = 105, MedicineName = "Лоратадин", ManufactureDate = now.AddMonths(-4), ExpirationDate = now.AddMonths(20), PackageCount = 30, PharmacyNumber = 5, Cost = 2865.00m },
                    new Medicine { MedicineCode = 106, MedicineName = "Омепразол", ManufactureDate = now.AddMonths(-2), ExpirationDate = now.AddMonths(22), PackageCount = 35, PharmacyNumber = 6, Cost = 7008.75m },
                    new Medicine { MedicineCode = 107, MedicineName = "Метформин", ManufactureDate = now.AddMonths(-1), ExpirationDate = now.AddMonths(24), PackageCount = 40, PharmacyNumber = 7, Cost = 7000.00m },
                    
                    // Дополнительные лекарства с разными сроками годности (10 разных значений)
                    new Medicine { MedicineCode = 101, MedicineName = "Аспирин", ManufactureDate = now.AddMonths(-14), ExpirationDate = now.AddMonths(-2), PackageCount = 5, PharmacyNumber = 1, Cost = 752.50m }, // истекший срок
                    new Medicine { MedicineCode = 102, MedicineName = "Парацетамол", ManufactureDate = now.AddMonths(-12), ExpirationDate = now.AddMonths(6), PackageCount = 12, PharmacyNumber = 2, Cost = 1440.00m },
                    new Medicine { MedicineCode = 103, MedicineName = "Ибупрофен", ManufactureDate = now.AddMonths(-9), ExpirationDate = now.AddMonths(9), PackageCount = 18, PharmacyNumber = 3, Cost = 3253.50m },
                    new Medicine { MedicineCode = 104, MedicineName = "Амоксициллин", ManufactureDate = now.AddMonths(-7), ExpirationDate = now.AddMonths(11), PackageCount = 22, PharmacyNumber = 4, Cost = 5500.00m },
                    new Medicine { MedicineCode = 105, MedicineName = "Лоратадин", ManufactureDate = now.AddMonths(-5), ExpirationDate = now.AddMonths(13), PackageCount = 28, PharmacyNumber = 5, Cost = 2674.00m },
                    new Medicine { MedicineCode = 106, MedicineName = "Омепразол", ManufactureDate = now.AddMonths(-3), ExpirationDate = now.AddMonths(15), PackageCount = 32, PharmacyNumber = 6, Cost = 6408.00m },
                    new Medicine { MedicineCode = 107, MedicineName = "Метформин", ManufactureDate = now.AddMonths(-11), ExpirationDate = now.AddMonths(-1), PackageCount = 8, PharmacyNumber = 7, Cost = 1400.00m }, // истекший срок
                    new Medicine { MedicineCode = 101, MedicineName = "Аспирин", ManufactureDate = now.AddMonths(-13), ExpirationDate = now.AddMonths(7), PackageCount = 14, PharmacyNumber = 1, Cost = 2107.00m },
                    new Medicine { MedicineCode = 102, MedicineName = "Парацетамол", ManufactureDate = now.AddMonths(-15), ExpirationDate = now.AddMonths(-3), PackageCount = 3, PharmacyNumber = 2, Cost = 360.00m } // истекший срок
                };

                context.Medicines.AddRange(medicines);
                context.SaveChanges();
            }
        }
    }
}
