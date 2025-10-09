using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasesController : ControllerBase
{
    private readonly AppDbContext _context;

    public PurchasesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Purchase>>> GetPurchases(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int? supplierId)
    {
        var query = _context.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.Details)
                .ThenInclude(d => d.Product)
            .AsQueryable();

        if (startDate.HasValue)
        {
            query = query.Where(p => p.PurchaseDate.Date >= startDate.Value.Date);
        }
        if (endDate.HasValue)
        {
            query = query.Where(p => p.PurchaseDate.Date <= endDate.Value.Date);
        }
        if (supplierId.HasValue)
            query = query.Where(p => p.SupplierId == supplierId.Value);

        return await query.OrderByDescending(p => p.PurchaseDate).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetPurchase(int id)
    {
        var purchase = await _context.Purchases.AsNoTracking()
            .Where(p => p.Id == id)
            .Include(p => p.Supplier)
            .Include(p => p.Details)
                .ThenInclude(d => d.Product)
            .Select(p => new
            {
                p.Id,
                p.PurchaseDate,
                p.Total,
                p.Notes,
                Supplier = new
                {
                    p.Supplier!.Id,
                    p.Supplier.Name
                },
                Items = p.Details!.Select(d => new
                {
                    d.Product!.Id,
                    d.Product.Name,
                    d.Quantity,
                    Price = d.UnitPrice
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (purchase == null)
        {
            return NotFound();
        }

        return purchase;
    }

    [HttpPost]
    public async Task<ActionResult<Purchase>> CreatePurchase(Purchase purchase)
    {
        // Validar que exista el proveedor
        if (!await _context.Suppliers.AnyAsync(s => s.Id == purchase.SupplierId))
        {
            return BadRequest("Proveedor no encontrado");
        }

        // Validar y actualizar productos
        foreach (var detail in purchase.Details ?? Enumerable.Empty<PurchaseDetail>())
        {
            var product = await _context.Products.FindAsync(detail.ProductId);
            if (product == null)
            {
                return BadRequest($"Producto con ID {detail.ProductId} no encontrado");
            }

            // Actualizar stock
            product.Stock += detail.Quantity;
            product.UpdatedAt = DateTime.UtcNow;
            
            // Calcular subtotal
            detail.UnitPrice = product.Price;
            detail.Subtotal = detail.UnitPrice * detail.Quantity;
        }

        // Calcular total
        purchase.Total = purchase.Details?.Sum(d => d.Subtotal) ?? 0;
        
        _context.Purchases.Add(purchase);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPurchase), new { id = purchase.Id }, purchase);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePurchase(int id)
    {
        var purchase = await _context.Purchases
            .Include(p => p.Details)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (purchase == null)
        {
            return NotFound();
        }

        // Revertir cambios en el stock
        foreach (var detail in purchase.Details ?? Enumerable.Empty<PurchaseDetail>())
        {
            var product = await _context.Products.FindAsync(detail.ProductId);
            if (product != null)
            {
                product.Stock -= detail.Quantity;
                product.UpdatedAt = DateTime.UtcNow;
            }
        }

        _context.Purchases.Remove(purchase);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}