using Lab3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MedicinesController : ControllerBase
    {
        private DataContext db;

        public MedicinesController(DataContext _db)
        {
            this.db = _db;
        }

        [HttpGet]
        public IAsyncEnumerable<Medicine> GetMedicines()
        {
            return db.Medicines.AsAsyncEnumerable();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMedicine(long id)
        {
            Medicine? m = await db.Medicines.FindAsync(id);
            if (m == null) return NotFound();
            return Ok(m);
        }

        [HttpPost]
        public async Task<IActionResult> SaveMedicine([FromBody] Medicine medicine)
        {
            await db.Medicines.AddAsync(medicine);
            await db.SaveChangesAsync();
            return Ok(medicine);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMedicine(Medicine medicine)
        {
            Medicine? m = await db.Medicines.FindAsync(medicine.MedicineId);
            if (m == null) return NotFound();
            m.MedicineCode = medicine.MedicineCode;
            m.MedicineName = medicine.MedicineName;
            m.ManufactureDate = medicine.ManufactureDate;
            m.ExpirationDate = medicine.ExpirationDate;
            m.PackageCount = medicine.PackageCount;
            m.PharmacyNumber = medicine.PharmacyNumber;
            m.Cost = medicine.Cost;
            db.Update(m);
            await db.SaveChangesAsync();
            return Ok(m);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicine(long id)
        {
            Medicine? m = await db.Medicines.FindAsync(id);
            if (m == null) return NotFound();
            db.Medicines.Remove(m);
            await db.SaveChangesAsync();
            return Ok(m);
        }

        // Удалить сведения о лекарствах, срок годности которых истек
        [HttpDelete("expired")]
        public async Task<IActionResult> DeleteExpiredMedicines()
        {
            var now = DateTime.Now;
            var expiredMedicines = await db.Medicines
                .Where(m => m.ExpirationDate < now)
                .ToListAsync();

            if (expiredMedicines.Count == 0)
            {
                return Ok(new { message = "Лекарств с истекшим сроком годности не найдено", deletedCount = 0 });
            }

            db.Medicines.RemoveRange(expiredMedicines);
            await db.SaveChangesAsync();

            return Ok(new { 
                message = $"Удалено лекарств с истекшим сроком годности: {expiredMedicines.Count}",
                deletedCount = expiredMedicines.Count,
                deletedMedicines = expiredMedicines.Select(m => new { 
                    m.MedicineId, 
                    m.MedicineName, 
                    m.ExpirationDate 
                })
            });
        }
    }
}

