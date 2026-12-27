using Microsoft.AspNetCore.Mvc;
using Al_shifa_pharmacy.models;
using Microsoft.AspNetCore.SignalR;
using System.Reflection.Metadata.Ecma335;
using Al_shifa_pharmacy.data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
namespace Al_shifa_pharmacy.controllers;

using Al_shifa_pharmacy.dtos;

[ApiController]
[Route("Api/[controller]")]


public class medicinecontroller : ControllerBase
{
    private readonly AppDbContext _db;
    public medicinecontroller(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<medicine>>> GetAll()
    {
        var medicine = await _db.Medicines.ToListAsync();
        return medicine;

    }

    [HttpGet("{id}")]
    public async Task<ActionResult<medicine>> GetById(int Id)
    {
        var medicine = await _db.Medicines.FindAsync(Id);
        if (medicine == null)
        {
            return NotFound();
        }
        return medicine;
    }
    [HttpPost]
    public async Task<ActionResult<medicine>> Add(Medicineinputdtos input)
    {
        if (input.ExpiryDate <= DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest("expiry date must be in the future");
        }

        var medicine = new medicine
        {
            Name = input.Name,
            Price = input.Price,
            Stock = input.Stock,
            Category = input.Category,
            Manufacturer = input.Manufacturer,
            Requiresprescription = input.Requiresprescription,
            ExpiryDate = input.ExpiryDate



        };


        _db.Medicines.Add(medicine);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = medicine.Id }, medicine);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int Id, Medicineinputdtos updated)
    {
        var medicine = await _db.Medicines.FindAsync(Id);
        if (updated.ExpiryDate <= DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest("expiry date must be in the future");
        }
        medicine.Name = updated.Name;
        medicine.Price = updated.Price;
        medicine.Category = updated.Category;
        medicine.Manufacturer = updated.Manufacturer;
        medicine.Stock = updated.Stock;
        medicine.Requiresprescription = updated.Requiresprescription;
        medicine.ExpiryDate = updated.ExpiryDate;
        await _db.SaveChangesAsync();
        return NoContent();

    }
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int Id)
    {
        var medicine = await _db.Medicines.FindAsync(Id);

        if (medicine == null)
        {
            return NotFound("no such medicine exists");

        }
        _db.Medicines.Remove(medicine);
        await _db.SaveChangesAsync();
        return Ok("request executed successfuly");


    }
    [HttpGet("low-stock")]
    public async Task<ActionResult<List<medicine>>> GetLowStock(int threshold = 10)
    {
        var result = await _db.Medicines
            .Where(m => m.Stock <= threshold)
            .OrderBy(m => m.Stock)
            .ToListAsync();

        return result;
    }

    [HttpGet("expiring-soon")]
    public async Task<ActionResult<List<medicine>>> GetExpiringSoon(int days = 30)
    {
        var limit = DateOnly.FromDateTime(DateTime.Today.AddDays(days));

        var result = await _db.Medicines
            .Where(m => m.ExpiryDate <= limit)
            .OrderBy(m => m.ExpiryDate)
            .ToListAsync();

        return result;
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<medicine>>> Search(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest("name is required");
        }

        var result = await _db.Medicines
            .Where(m => m.Name.Contains(name))
            .ToListAsync();

        return result;
    }

}