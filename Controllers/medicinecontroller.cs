using Microsoft.AspNetCore.Mvc;
using Al_shifa_pharmacy.models;
using Microsoft.AspNetCore.SignalR;
using System.Reflection.Metadata.Ecma335;
using Al_shifa_pharmacy.data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
namespace Al_shifa_pharmacy.controllers;

using Microsoft.AspNetCore.Authorization;
using Al_shifa_pharmacy.dtos;

[ApiController]
[Authorize]
[Route("Api/[controller]")]


public class medicinecontroller : ControllerBase
{
    private readonly AppDbContext _db;
    public medicinecontroller(AppDbContext db)
    {
        _db = db;
    }
    private IQueryable<MedicineResponseDto> MedicineQuery()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return _db.Medicines.Select(m => new MedicineResponseDto
        {
            Id = m.Id,
            Name = m.Name,
            Category = m.Category,
            Manufacturer = m.Manufacturer,
            Price = m.Price,
            RequiresPrescription = m.RequiresPrescription,
            TotalStock = m.Batches.Where(b => b.ExpiryDate > today).Sum(b => b.Quantity),
            NearestExpiry = m.Batches
            .Where(b => b.Quantity > 0 && b.ExpiryDate > today)
            .Min(b => (DateOnly?)b.ExpiryDate)
        });
    }
    [HttpGet]
    public async Task<ActionResult<List<MedicineResponseDto>>> GetAll()
    {
        return await MedicineQuery().ToListAsync();

    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MedicineResponseDto>> GetById(int id)
    {
        var medicine = await MedicineQuery().FirstOrDefaultAsync(m => m.Id == id);

        if (medicine == null)
        {
            return NotFound();
        }

        return medicine;
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<medicine>> Add(Medicineinputdtos input)
    {
        

        var medicine = new medicine
        {
            Name = input.Name,
            Price = input.Price,
          
            Category = input.Category,
            Manufacturer = input.Manufacturer,
          
          



        };


        _db.Medicines.Add(medicine);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = medicine.Id }, medicine);
    }
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Update(int Id, Medicineinputdtos updated)
    {
        var medicine = await _db.Medicines.FindAsync(Id);

        medicine.Name = updated.Name;
        medicine.Price = updated.Price;
        medicine.Category = updated.Category;
        medicine.Manufacturer = updated.Manufacturer;

     
        await _db.SaveChangesAsync();
        return NoContent();

    }
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int Id)
    {
        var medicine = await _db.Medicines.FindAsync(Id);
        if (await _db.Salesitems.AnyAsync(s => s.MedicineId == Id) ||
    await _db.PurchaseItems.AnyAsync(p => p.MedicineId == Id))
        {
            return Conflict("medicine has sales or purchase history and cannot be deleted");
        }
        if (medicine == null)
        {
            return NotFound("no such medicine exists");

        }
        _db.Medicines.Remove(medicine);
        await _db.SaveChangesAsync();
        return Ok("request executed successfuly");


    }
    [HttpGet("low-stock")]
    public async Task<ActionResult<List<MedicineResponseDto>>> GetLowStock(int threshold = 10)
    {
        return await MedicineQuery()
            .Where(m => m.TotalStock <= threshold)
            .OrderBy(m => m.TotalStock)
            .ToListAsync();
    }




    [HttpGet("expiring-soon")]
    public async Task<ActionResult<List<BatchAlertDto>>> GetExpiringSoon(int days = 30)
    {
        var limit = DateOnly.FromDateTime(DateTime.Today.AddDays(days));

        return await _db.Batches
            .Where(b => b.Quantity > 0 && b.ExpiryDate <= limit)
            .OrderBy(b => b.ExpiryDate)
            .Select(b => new BatchAlertDto
            {
                MedicineName = b.Medicine!.Name,
                BatchNumber = b.Batchnumber,
                Quantity = b.Quantity,
                ExpiryDate = b.ExpiryDate
            })
            .ToListAsync();
    }



    [HttpGet("search")]
    public async Task<ActionResult<List<MedicineResponseDto>>> Search(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest("name is required");
        }

        return await MedicineQuery()
            .Where(m => m.Name.Contains(name))
            .ToListAsync();
    }
}