using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Al_shifa_pharmacy.data;

namespace Al_shifa_pharmacy.controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReportsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("daily-sales")]
    public async Task<ActionResult> DailySales(DateOnly from, DateOnly to)
    {
        if (from > to)
        {
            return BadRequest("from must be before to");
        }

        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var data = await _db.Sales
            .Where(s => s.SaleDate >= start && s.SaleDate < end)
            .GroupBy(s => s.SaleDate.Date)
            .Select(g => new
            {
                Date = g.Key,
                BillCount = g.Count(),
                Total = g.Sum(s => s.TotalAmount)
            })
            .OrderBy(x => x.Date)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("top-medicines")]
    public async Task<ActionResult> TopMedicines(int days = 30, int take = 10)
    {
        var since = DateTime.Today.AddDays(-days);

        var data = await _db.Salesitems
            .Where(i => i.Sale!.SaleDate >= since)
            .GroupBy(i => new { i.MedicineId, i.Medicine!.Name })
            .Select(g => new
            {
                g.Key.MedicineId,
                MedicineName = g.Key.Name,
                UnitsSold = g.Sum(i => i.Quantity),
                Revenue = g.Sum(i => i.Quantity * i.UnitPrice)
            })
            .OrderByDescending(x => x.UnitsSold)
            .Take(take)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("profit")]
    public async Task<ActionResult> Profit(DateOnly from, DateOnly to)
    {
        if (from > to)
        {
            return BadRequest("from must be before to");
        }

        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var items = _db.Salesitems.Where(i => i.Sale!.SaleDate >= start && i.Sale.SaleDate < end);

        var revenue = await items.SumAsync(i => (decimal?)(i.Quantity * i.UnitPrice)) ?? 0;
        var cost = await items.SumAsync(i => (decimal?)(i.Quantity * i.Batch!.PurchasedPrice)) ?? 0;

        return Ok(new { From = from, To = to, Revenue = revenue, Cost = cost, Profit = revenue - cost });
    }

    [HttpGet("stock-value")]
    public async Task<ActionResult> StockValue()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var value = await _db.Batches
            .Where(b => b.Quantity > 0 && b.ExpiryDate > today)
            .SumAsync(b => (decimal?)(b.Quantity * b.PurchasedPrice)) ?? 0;

        var expiredValue = await _db.Batches
            .Where(b => b.Quantity > 0 && b.ExpiryDate <= today)
            .SumAsync(b => (decimal?)(b.Quantity * b.PurchasedPrice)) ?? 0;

        return Ok(new { SellableStockValue = value, ExpiredStockLoss = expiredValue });
    }
}