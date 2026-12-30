using Al_shifa_pharmacy.models;
using System.Net;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.AspNetCore.Authorization;

namespace Al_shifa_pharmacy.Controllers;
using Al_shifa_pharmacy.data;
using Al_shifa_pharmacy.dtos;
    using Al_shifa_pharmacy.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Authorize]

[Route("api/medicine/{medicineid}/Batches")]
public class BatchController : ControllerBase
    {

    private readonly AppDbContext _db;
    public BatchController(AppDbContext db)
    {
        _db = db;
    }
    [HttpGet]
    public async Task<ActionResult<List<Batch>>> GetBatches(int medicineId)
    {
        var exists = await _db.Medicines.AnyAsync(m => m.Id == medicineId);

        if (!exists)
        {
            return NotFound("no such medicine");
        }

        var batches = await _db.Batches
            .Where(b => b.MedicineId == medicineId)
            .OrderBy(b => b.ExpiryDate)
            .ToListAsync();

        return batches;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Batch>> AddBatch(int medicineId, BatchInputdtos input)
    {
        if (input.ExpiryDate <= DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest("expiry date must be in the future");
        }

        var exists = await _db.Medicines.AnyAsync(m => m.Id == medicineId);

        if (!exists)
        {
            return NotFound("no such medicine");
        }

        var batch = new Batch
        {
            MedicineId = medicineId,
            Batchnumber = input.Batchnumber,
            Quantity = input.Quantity,
            ExpiryDate = input.ExpiryDate,
            PurchasedPrice = input.PurchasedPrice,
            RecievedDate = DateOnly.FromDateTime(DateTime.Today)
        };

        _db.Batches.Add(batch);
        await _db.SaveChangesAsync();

        return Ok(batch);
    }
}
