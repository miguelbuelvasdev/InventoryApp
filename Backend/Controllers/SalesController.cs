using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _context;

    public SalesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Sale>>> GetSales(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] string? customerName,
        [FromQuery] decimal? minAmount)
    {
        var query = _context.Sales
            .Include(s => s.Details!)
            .ThenInclude(d => d.Product!)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(s => s.SaleDate.Date >= startDate.Value.Date);
        if (endDate.HasValue)
            query = query.Where(s => s.SaleDate.Date <= endDate.Value.Date);
        if (!string.IsNullOrEmpty(customerName))
            query = query.Where(s => s.CustomerName != null && s.CustomerName.ToLower().Contains(customerName.ToLower()));
        if (minAmount.HasValue)
            query = query.Where(s => s.Total >= minAmount.Value);


        return await query.OrderByDescending(s => s.SaleDate).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Sale>> GetSale(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Details!)
            .ThenInclude(d => d.Product!)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale == null)
        {
            return NotFound();
        }

        return sale;
    }

    [HttpPost]
    public async Task<ActionResult<Sale>> CreateSale(Sale sale)
    {
        if (sale.Details == null || !sale.Details.Any())
        {
            return BadRequest("La venta debe tener al menos un detalle");
        }

        // Validar y actualizar productos
        foreach (var detail in sale.Details)
        {
            var product = await _context.Products.FindAsync(detail.ProductId);
            if (product == null)
            {
                return BadRequest($"Producto con ID {detail.ProductId} no encontrado");
            }

            // Verificar stock disponible
            if (product.Stock < detail.Quantity)
            {
                return BadRequest($"Stock insuficiente para el producto {product.Name}. Disponible: {product.Stock}");
            }

            // Actualizar stock
            product.Stock -= detail.Quantity;
            product.UpdatedAt = DateTime.UtcNow;
            
            // Calcular subtotal
            detail.UnitPrice = product.Price;
            detail.Subtotal = detail.UnitPrice * detail.Quantity;
        }

        // Calcular total
        sale.Total = sale.Details.Sum(d => d.Subtotal);
        sale.SaleDate = DateTime.UtcNow;
        
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSale), new { id = sale.Id }, sale);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSale(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Details!)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale == null)
        {
            return NotFound();
        }

        if (sale.Details != null)
        {
            // Revertir cambios en el stock
            foreach (var detail in sale.Details)
            {
                var product = await _context.Products.FindAsync(detail.ProductId);
                if (product != null)
                {
                    product.Stock += detail.Quantity;
                    product.UpdatedAt = DateTime.UtcNow;
                }
            }
        }

        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("daily-summary")]
    public async Task<ActionResult<object>> GetDailySales(DateTime date)
    {
        var dailySales = await _context.Sales
            .Where(s => s.SaleDate.Date == date.Date)
            .Include(s => s.Details!)
            .ThenInclude(d => d.Product!)
            .ToListAsync();

        var summary = new
        {
            Date = date.Date,
            TotalSales = dailySales.Count,
            TotalAmount = dailySales.Sum(s => s.Total),
            Products = dailySales
                .Where(s => s.Details != null)
                .SelectMany(s => s.Details!)
                .Where(d => d.Product != null)
                .GroupBy(d => d.Product!.Name)
                .Select(g => new
                {
                    ProductName = g.Key,
                    QuantitySold = g.Sum(d => d.Quantity),
                    TotalAmount = g.Sum(d => d.Subtotal)
                })
                .OrderByDescending(p => p.QuantitySold)
                .ToList()
        };

        return summary;
    }
}