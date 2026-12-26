using Microsoft.AspNetCore.Mvc;
using Al_shifa_pharmacy.models;
using Microsoft.AspNetCore.SignalR;
using System.Reflection.Metadata.Ecma335;
using Al_shifa_pharmacy.data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
namespace Al_shifa_pharmacy.controllers;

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
    public async Task<ActionResult<List<medicine>>>GetAll()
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
    public async Task<ActionResult<medicine>> Add(medicine newMedicine)
    {
        if (string.IsNullOrWhiteSpace(newMedicine.Name) || (newMedicine.Price <= 0)){
            return BadRequest("name cannot be empty and price must be greater than 0");


        }
       
        
        _db.Medicines.Add(newMedicine);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = newMedicine.Id }, newMedicine);
    }
    [HttpPut("{id}")]
    public async Task< ActionResult> Update (int Id,  medicine updated)
    {
        var medicine = await _db.Medicines.FindAsync(Id);
        if (medicine == null)
        {
            return NotFound("no medicine exists");
        }
      medicine.Name = updated.Name;
        medicine.Price = updated.Price;
        medicine.Category = updated.Category;
      medicine.Category = updated.Manufacturer;
  medicine.Stock = updated.Stock;
        medicine.Requiresprescription = updated.Requiresprescription;
       medicine.ExpiryDate = updated.ExpiryDate;
        await _db.SaveChangesAsync();
        return NoContent();

    }
    [HttpDelete("{id}")]
    public async Task <ActionResult> Delete (int Id)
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
    

    }
    
