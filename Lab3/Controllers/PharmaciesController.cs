using Lab3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PharmaciesController : ControllerBase
    {
        private DataContext db;

        public PharmaciesController(DataContext _db)
        {
            this.db = _db;
        }

        [HttpGet]
        public IAsyncEnumerable<Pharmacy> GetPharmacies()
        {
            return db.Pharmacies.AsAsyncEnumerable();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPharmacy(long id)
        {
            Pharmacy? p = await db.Pharmacies.FindAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        // Получить сведения об аптеках, в которых есть указанное лекарство (с указанием цены лекарства)
        [HttpGet("with-medicine/{medicineCode}")]
        public async Task<IActionResult> GetPharmaciesWithMedicine(int medicineCode)
        {
            var pharmacies = await db.Pharmacies
                .Where(p => p.MedicineCode == medicineCode)
                .Select(p => new
                {
                    PharmacyId = p.PharmacyId,
                    MedicineCode = p.MedicineCode,
                    MedicineName = p.MedicineName,
                    PricePerUnit = p.PricePerUnit
                })
                .ToListAsync();

            if (pharmacies == null || pharmacies.Count == 0)
            {
                return NotFound($"Аптеки с лекарством код {medicineCode} не найдены");
            }

            return Ok(pharmacies);
        }

        [HttpPost]
        public async Task<IActionResult> SavePharmacy([FromBody] Pharmacy pharmacy)
        {
            await db.Pharmacies.AddAsync(pharmacy);
            await db.SaveChangesAsync();
            return Ok(pharmacy);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePharmacy(Pharmacy pharmacy)
        {
            Pharmacy? p = await db.Pharmacies.FindAsync(pharmacy.PharmacyId);
            if (p == null) return NotFound();
            p.MedicineCode = pharmacy.MedicineCode;
            p.MedicineName = pharmacy.MedicineName;
            p.PricePerUnit = pharmacy.PricePerUnit;
            db.Update(p);
            await db.SaveChangesAsync();
            return Ok(p);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePharmacy(long id)
        {
            Pharmacy? p = await db.Pharmacies.FindAsync(id);
            if (p == null) return NotFound();
            db.Pharmacies.Remove(p);
            await db.SaveChangesAsync();
            return Ok(p);
        }
    }
}

