using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Al_shifa_pharmacy.data;
using Al_shifa_pharmacy.dtos;
using Al_shifa_pharmacy.models;
using Microsoft.AspNetCore.Authorization;

namespace Al_shifa_pharmacy.controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SuppliersController : ControllerBase
{
    private readonly AppDbContext _db;

    public SuppliersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Supplier>>> GetAll()
    {
        return await _db.Suppliers.OrderBy(s => s.Name).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Supplier>> GetById(int id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);

        if (supplier == null)
        {
            return NotFound();
        }

        return supplier;
    }

    [HttpPost]
    public async Task<ActionResult<Supplier>> Add(SupplierInputDto input)
    {
        var supplier = new Supplier
        {
            Name = input.Name,
            Phone = input.Phone,
            Address = input.Address
        };

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, SupplierInputDto input)
    {
        var supplier = await _db.Suppliers.FindAsync(id);

        if (supplier == null)
        {
            return NotFound();
        }

        supplier.Name = input.Name;
        supplier.Phone = input.Phone;
        supplier.Address = input.Address;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);

        if (supplier == null)
        {
            return NotFound();
        }

        if (await _db.Purchases.AnyAsync(p => p.SupplierId == id))
        {
            return Conflict("supplier has purchase history and cannot be deleted");
        }

        _db.Suppliers.Remove(supplier);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}