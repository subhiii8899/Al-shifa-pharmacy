using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Al_shifa_pharmacy.data;
using Al_shifa_pharmacy.dtos;
using Al_shifa_pharmacy.models;
using Microsoft.AspNetCore.Authorization;
namespace Al_shifa_pharmacy.controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class salesController : ControllerBase
{
    private readonly AppDbContext _db;

    public salesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var sales = await _db.Sales
            .OrderByDescending(s => s.SaleDate)
            .Take(100)
            .Select(s => new { s.Id, s.SaleDate, s.TotalAmount, ItemCount = s.Items.Count })
            .ToListAsync();

        return Ok(sales);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {
        var sale = await _db.Sales
            .Where(s => s.Id == id)
            .Select(s => new
            {
                s.Id,
                s.SaleDate,
                s.TotalAmount,
                Items = s.Items.Select(i => new
                {
                    MedicineName = i.Medicine!.Name,
                    BatchNumber = i.Batch!.Batchnumber,
                    i.Quantity,
                    i.UnitPrice,
                    LineTotal = i.Quantity * i.UnitPrice
                })
            })
            .FirstOrDefaultAsync();

        if (sale == null)
        {
            return NotFound();
        }

        return Ok(sale);
    }

    [HttpGet("today")]
    public async Task<ActionResult> Today()
    {
        var start = DateTime.Today;
        var end = start.AddDays(1);

        var query = _db.Sales.Where(s => s.SaleDate >= start && s.SaleDate < end);
        var count = await query.CountAsync();
        var total = await query.SumAsync(s => (decimal?)s.TotalAmount) ?? 0;

        return Ok(new { Date = DateOnly.FromDateTime(start), BillCount = count, TotalSales = total });
    }

    [HttpPost]
    public async Task<ActionResult> Create(SaleInputDto input)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var lines = input.Items
            .GroupBy(i => i.MedicineId)
            .Select(g => new { MedicineId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var ids = lines.Select(l => l.MedicineId).ToList();
        var medicines = await _db.Medicines.Where(m => ids.Contains(m.Id)).ToListAsync();

        if (medicines.Count != ids.Count)
        {
            return BadRequest("one or more medicines do not exist");
        }

        var restricted = medicines.Where(m => m.RequiresPrescription).ToList();

        if (restricted.Count > 0 && !input.PrescriptionVerified)
        {
            return BadRequest("prescription required for: " + string.Join(", ", restricted.Select(m => m.Name)));
        }

        var sale = new Sale { SaleDate = DateTime.Now };
        var receipt = new List<object>();
        decimal total = 0;

        foreach (var line in lines)
        {
            var medicine = medicines.First(m => m.Id == line.MedicineId);

            var batches = await _db.Batches
                .Where(b => b.MedicineId == line.MedicineId && b.Quantity > 0 && b.ExpiryDate > today)
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync();

            var available = batches.Sum(b => b.Quantity);

            if (available < line.Quantity)
            {
                return BadRequest($"not enough stock for {medicine.Name}. available: {available}");
            }

            var remaining = line.Quantity;

            foreach (var batch in batches)
            {
                if (remaining == 0)
                {
                    break;
                }

                var take = Math.Min(batch.Quantity, remaining);
                batch.Quantity -= take;
                remaining -= take;

                sale.Items.Add(new SaleItem
                {
                    MedicineId = medicine.Id,
                    BatchId = batch.Id,
                    Quantity = take,
                    UnitPrice = medicine.Price
                });

                receipt.Add(new
                {
                    MedicineName = medicine.Name,
                    batch.Batchnumber,
                    Quantity = take,
                    UnitPrice = medicine.Price,
                    LineTotal = take * medicine.Price
                });

                total += take * medicine.Price;
            }
        }

        sale.TotalAmount = total;
        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();   

        return CreatedAtAction(nameof(GetById), new { id = sale.Id },
            new { sale.Id, sale.SaleDate, sale.TotalAmount, Items = receipt });
    }
}