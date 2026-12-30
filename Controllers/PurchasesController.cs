using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Al_shifa_pharmacy.data;
using Al_shifa_pharmacy.dtos;
using Al_shifa_pharmacy.models;
using Microsoft.AspNetCore.Authorization;

namespace Al_shifa_pharmacy.controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class PurchasesController : ControllerBase
{
    private readonly AppDbContext _db;

    public PurchasesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var purchases = await _db.Purchases
            .OrderByDescending(p => p.PurchaseDate)
            .Select(p => new
            {
                p.Id,
                SupplierName = p.Supplier!.Name,
                p.PurchaseDate,
                p.TotalAmount,
                ItemCount = p.Items.Count
            })
            .ToListAsync();

        return Ok(purchases);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var purchase = await _db.Purchases
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                SupplierName = p.Supplier!.Name,
                p.PurchaseDate,
                p.TotalAmount,
                Items = p.Items.Select(i => new
                {
                    MedicineName = i.Medicine!.Name,
                    i.BatchNumber,
                    i.Quantity,
                    i.ExpiryDate,
                    i.UnitCost
                })
            })
            .FirstOrDefaultAsync();

        if (purchase == null)
        {
            return NotFound();
        }

        return Ok(purchase);
    }

    [HttpPost]
    public async Task<ActionResult> Create(PurchaseInputDto input)
    {
        var supplier = await _db.Suppliers.FindAsync(input.SupplierId);

        if (supplier == null)
        {
            return NotFound("no such supplier");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);

        foreach (var item in input.Items)
        {
            if (item.ExpiryDate <= today)
            {
                return BadRequest("expiry date must be in the future for batch " + item.BatchNumber);
            }
        }

        var ids = input.Items.Select(i => i.MedicineId).Distinct().ToList();
        var foundCount = await _db.Medicines.CountAsync(m => ids.Contains(m.Id));

        if (foundCount != ids.Count)
        {
            return BadRequest("one or more medicines do not exist");
        }

        var purchase = new Purchase
        {
            SupplierId = input.SupplierId,
            PurchaseDate = DateTime.Now
        };

        decimal total = 0;

        foreach (var item in input.Items)
        {
            purchase.Items.Add(new PurchaseItem
            {
                MedicineId = item.MedicineId,
                BatchNumber = item.BatchNumber,
                Quantity = item.Quantity,
                ExpiryDate = item.ExpiryDate,
                UnitCost = item.UnitCost
            });

            _db.Batches.Add(new Batch
            {
                MedicineId = item.MedicineId,
                Batchnumber = item.BatchNumber,
                Quantity = item.Quantity,
                ExpiryDate = item.ExpiryDate,
                PurchasedPrice = item.UnitCost,
                RecievedDate = today
            });

            total += item.Quantity * item.UnitCost;
        }

        purchase.TotalAmount = total;
        _db.Purchases.Add(purchase);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = purchase.Id }, new { purchase.Id, purchase.TotalAmount });
    }
}
