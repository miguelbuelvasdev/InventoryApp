using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Data;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using System.Globalization;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("inventory-summary")]
    [SwaggerOperation(
        Summary = "Obtiene un resumen del inventario",
        Description = "Retorna estadísticas generales del inventario incluyendo total de productos, valor total, productos con bajo stock, etc.",
        Tags = new[] { "Reportes" }
    )]
    public async Task<ActionResult<object>> GetInventorySummary()
    {
        var products = await _context.Products.ToListAsync();
        
        var summary = new
        {
            TotalProducts = products.Count,
            TotalStock = products.Sum(p => p.Stock),
            TotalValue = products.Sum(p => p.Price * p.Stock),
            LowStockProducts = products.Count(p => p.Stock <= p.MinimumStock),
            OutOfStockProducts = products.Count(p => p.Stock == 0),
            AveragePrice = products.Any() ? products.Average(p => p.Price) : 0
        };

        return summary;
    }

    [HttpGet("top-selling-products")]
    [SwaggerOperation(
        Summary = "Obtiene los productos más vendidos",
        Description = "Retorna una lista de los productos más vendidos con estadísticas de ventas",
        Tags = new[] { "Reportes" }
    )]
    public async Task<ActionResult<object>> GetTopSellingProducts(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int top = 10)
    {
        var query = _context.SaleDetails
            .Include(sd => sd.Product!)
            .Include(sd => sd.Sale)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(sd => sd.Sale!.SaleDate >= startDate.Value);
        
        if (endDate.HasValue)
            query = query.Where(sd => sd.Sale!.SaleDate <= endDate.Value);

        var topProducts = await query
            .GroupBy(sd => new { sd.ProductId, sd.Product!.Name })
            .Select(g => new
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                TotalQuantitySold = g.Sum(sd => sd.Quantity),
                TotalRevenue = g.Sum(sd => sd.Subtotal),
                AveragePrice = g.Average(sd => sd.UnitPrice)
            })
            .OrderByDescending(x => x.TotalQuantitySold)
            .Take(top)
            .ToListAsync();

        return topProducts;
    }

    [HttpGet("top-purchased-products")]
    public async Task<ActionResult<object>> GetTopPurchasedProducts(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int top = 10)
    {
        var query = _context.PurchaseDetails
            .Include(pd => pd.Product!)
            .Include(pd => pd.Purchase)
            .Include(pd => pd.Purchase!.Supplier)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(pd => pd.Purchase!.PurchaseDate >= startDate.Value);
        
        if (endDate.HasValue)
            query = query.Where(pd => pd.Purchase!.PurchaseDate <= endDate.Value);

        var topProducts = await query
            .GroupBy(pd => new { pd.ProductId, pd.Product!.Name })
            .Select(g => new
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                TotalQuantityPurchased = g.Sum(pd => pd.Quantity),
                TotalCost = g.Sum(pd => pd.Subtotal),
                AveragePrice = g.Average(pd => pd.UnitPrice),
                TopSuppliers = g.GroupBy(pd => new { pd.Purchase!.SupplierId, pd.Purchase.Supplier!.Name })
                    .Select(sg => new
                    {
                        SupplierId = sg.Key.SupplierId,
                        SupplierName = sg.Key.Name,
                        Quantity = sg.Sum(pd => pd.Quantity)
                    })
                    .OrderByDescending(s => s.Quantity)
                    .Take(3)
            })
            .OrderByDescending(x => x.TotalQuantityPurchased)
            .Take(top)
            .ToListAsync();

        return topProducts;
    }

    [HttpGet("sales-trends")]
    [SwaggerOperation(
        Summary = "Obtiene tendencias de ventas",
        Description = "Retorna análisis de tendencias de ventas por período (diario, semanal, mensual)",
        Tags = new[] { "Reportes" }
    )]
    public async Task<ActionResult<object>> GetSalesTrends(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string period = "daily") // daily, weekly, monthly
    {
        var sales = await _context.Sales
            .Include(s => s.Details!)
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
            .ToListAsync();

        var trends = period.ToLower() switch
        {
            "weekly" => sales
                .GroupBy(s => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                    s.SaleDate, 
                    CalendarWeekRule.FirstFourDayWeek, 
                    DayOfWeek.Monday))
                .Select(g => new
                {
                    Period = $"Week {g.Key}",
                    TotalSales = g.Count(),
                    TotalAmount = g.Sum(s => s.Total),
                    AverageAmount = g.Average(s => s.Total),
                    ItemsSold = g.Sum(s => s.Details!.Sum(d => d.Quantity))
                })
                .OrderBy(x => x.Period),

            "monthly" => sales
                .GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month })
                .Select(g => new
                {
                    Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                    TotalSales = g.Count(),
                    TotalAmount = g.Sum(s => s.Total),
                    AverageAmount = g.Average(s => s.Total),
                    ItemsSold = g.Sum(s => s.Details!.Sum(d => d.Quantity))
                })
                .OrderBy(x => x.Period),

            _ => sales // daily
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new
                {
                    Period = g.Key.ToString("yyyy-MM-dd"),
                    TotalSales = g.Count(),
                    TotalAmount = g.Sum(s => s.Total),
                    AverageAmount = g.Average(s => s.Total),
                    ItemsSold = g.Sum(s => s.Details!.Sum(d => d.Quantity))
                })
                .OrderBy(x => x.Period)
        };

        return trends.ToList();
    }

    [HttpGet("sales-summary")]
    [SwaggerOperation(
        Summary = "Obtiene un resumen de las ventas",
        Description = "Retorna estadísticas de ventas basadas en los filtros proporcionados.",
        Tags = new[] { "Reportes" }
    )]
    public async Task<ActionResult<object>> GetSalesSummary([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] string? customerName, [FromQuery] decimal? minAmount)
    {
        var query = _context.Sales.AsQueryable();

        if (startDate.HasValue) query = query.Where(s => s.SaleDate >= startDate.Value);
        if (endDate.HasValue) query = query.Where(s => s.SaleDate <= endDate.Value);
        if (!string.IsNullOrEmpty(customerName)) query = query.Where(s => s.CustomerName.Contains(customerName));
        if (minAmount.HasValue) query = query.Where(s => s.Total >= minAmount.Value);

        var sales = await query.ToListAsync();

        var summary = new
        {
            TotalSales = sales.Sum(s => s.Total),
            AverageSale = sales.Any() ? sales.Average(s => s.Total) : 0,
            TotalTransactions = sales.Count
        };

        return Ok(summary);
    }

    [HttpGet("purchases-summary")]
    [SwaggerOperation(
        Summary = "Obtiene un resumen de las compras",
        Description = "Retorna estadísticas de compras basadas en los filtros proporcionados.",
        Tags = new[] { "Reportes" }
    )]
    public async Task<ActionResult<object>> GetPurchasesSummary([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] int? supplierId)
    {
        var query = _context.Purchases.AsQueryable();

        if (startDate.HasValue) query = query.Where(p => p.PurchaseDate >= startDate.Value);
        if (endDate.HasValue) query = query.Where(p => p.PurchaseDate <= endDate.Value);
        if (supplierId.HasValue) query = query.Where(p => p.SupplierId == supplierId.Value);

        var purchases = await query.ToListAsync();

        return Ok(new { TotalAmount = purchases.Sum(p => p.Total) });
    }

    [HttpGet("supplier-performance")]
    [SwaggerOperation(
        Summary = "Obtiene rendimiento de proveedores",
        Description = "Retorna análisis del rendimiento de proveedores incluyendo compras totales y productos principales",
        Tags = new[] { "Reportes" }
    )]
    public async Task<ActionResult<object>> GetSupplierPerformance(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var query = _context.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.Details!)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(p => p.PurchaseDate >= startDate.Value);
        
        if (endDate.HasValue)
            query = query.Where(p => p.PurchaseDate <= endDate.Value);

        var performance = await query
            .GroupBy(p => new { p.SupplierId, p.Supplier!.Name })
            .Select(g => new
            {
                SupplierId = g.Key.SupplierId,
                SupplierName = g.Key.Name,
                TotalPurchases = g.Count(),
                TotalAmount = g.Sum(p => p.Total),
                AveragePurchaseAmount = g.Average(p => p.Total),
                TotalItems = g.Sum(p => p.Details!.Sum(d => d.Quantity)),
                TopProducts = g.SelectMany(p => p.Details!)
                    .GroupBy(d => new { d.ProductId, d.Product!.Name })
                    .Select(pg => new
                    {
                        ProductId = pg.Key.ProductId,
                        ProductName = pg.Key.Name,
                        Quantity = pg.Sum(d => d.Quantity),
                        Total = pg.Sum(d => d.Subtotal)
                    })
                    .OrderByDescending(p => p.Quantity)
                    .Take(5)
            })
            .OrderByDescending(x => x.TotalAmount)
            .ToListAsync();

        return performance;
    }

    [HttpGet("inventory-movements")]
    [SwaggerOperation(
        Summary = "Obtiene movimientos de inventario",
        Description = "Retorna todos los movimientos de inventario (compras y ventas) para un producto específico",
        Tags = new[] { "Reportes" }
    )]
    public async Task<ActionResult<object>> GetInventoryMovements(
        int productId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
            return NotFound("Producto no encontrado");

        // Obtener compras
        var purchaseQuery = _context.PurchaseDetails
            .Include(pd => pd.Purchase)
            .Where(pd => pd.ProductId == productId)
            .AsQueryable();

        // Obtener ventas
        var saleQuery = _context.SaleDetails
            .Include(sd => sd.Sale)
            .Where(sd => sd.ProductId == productId)
            .AsQueryable();

        if (startDate.HasValue)
        {
            purchaseQuery = purchaseQuery.Where(pd => pd.Purchase!.PurchaseDate >= startDate.Value);
            saleQuery = saleQuery.Where(sd => sd.Sale!.SaleDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            purchaseQuery = purchaseQuery.Where(pd => pd.Purchase!.PurchaseDate <= endDate.Value);
            saleQuery = saleQuery.Where(sd => sd.Sale!.SaleDate <= endDate.Value);
        }

        var purchases = await purchaseQuery
            .Select(pd => new
            {
                Date = pd.Purchase!.PurchaseDate,
                Type = "Compra",
                Quantity = pd.Quantity,
                UnitPrice = pd.UnitPrice,
                Total = pd.Subtotal
            })
            .ToListAsync();

        var sales = await saleQuery
            .Select(sd => new
            {
                Date = sd.Sale!.SaleDate,
                Type = "Venta",
                Quantity = -sd.Quantity, // Negativo para indicar salida
                UnitPrice = sd.UnitPrice,
                Total = sd.Subtotal
            })
            .ToListAsync();

        var movements = purchases.Concat(sales)
            .OrderBy(m => m.Date)
            .ToList();

        var summary = new
        {
            ProductId = product.Id,
            ProductName = product.Name,
            CurrentStock = product.Stock,
            TotalPurchased = purchases.Sum(p => p.Quantity),
            TotalSold = -sales.Sum(s => s.Quantity),
            AveragePurchasePrice = purchases.Any() ? purchases.Average(p => p.UnitPrice) : 0,
            AverageSalePrice = sales.Any() ? sales.Average(s => s.UnitPrice) : 0,
            Movements = movements
        };

        return summary;
    }

    [HttpGet("low-stock-analysis")]
    [SwaggerOperation(
        Summary = "Obtiene análisis de productos con bajo stock",
        Description = "Retorna análisis detallado de productos con bajo stock, incluyendo días estimados hasta agotamiento",
        Tags = new[] { "Reportes" }
    )]
    public async Task<ActionResult<object>> GetLowStockAnalysis()
    {
        var lowStockProductIds = await _context.Products
            .Where(p => p.Stock <= p.MinimumStock)
            .Select(p => p.Id)
            .ToListAsync();

        if (!lowStockProductIds.Any())
        {
            return Ok(new List<object>());
        }

        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

        var salesData = await _context.SaleDetails
            .Where(sd => lowStockProductIds.Contains(sd.ProductId) && sd.Sale!.SaleDate >= thirtyDaysAgo)
            .GroupBy(sd => sd.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageDemand = g.Average(sd => sd.Quantity)
            })
            .ToDictionaryAsync(x => x.ProductId, x => x.AverageDemand);

        var lowStockProducts = await _context.Products
            .Where(p => lowStockProductIds.Contains(p.Id))
            .Select(p => new {
                p.Id,
                p.Name,
                p.Stock,
                p.MinimumStock,
                LastPurchase = _context.PurchaseDetails
                                .Where(pd => pd.ProductId == p.Id)
                                .OrderByDescending(pd => pd.Purchase!.PurchaseDate)
                                .Select(pd => new {
                                    Date = pd.Purchase!.PurchaseDate,
                                    Quantity = pd.Quantity,
                                    UnitPrice = pd.UnitPrice,
                                    SupplierName = pd.Purchase.Supplier!.Name
                                }).FirstOrDefault()
            }).ToListAsync();

        var result = lowStockProducts.Select(p => {
            var averageDemand = salesData.ContainsKey(p.Id) ? salesData[p.Id] : 0;
            return new {
                ProductId = p.Id,
                ProductName = p.Name,
                CurrentStock = p.Stock,
                MinimumStock = p.MinimumStock,
                DaysUntilStockout = p.Stock > 0 && averageDemand > 0 ? p.Stock / averageDemand : 0,
                LastPurchase = p.LastPurchase,
                AverageDemand = averageDemand
            };
        })
            .OrderBy(p => p.DaysUntilStockout)
            .ToList();

        return result;
    }
}