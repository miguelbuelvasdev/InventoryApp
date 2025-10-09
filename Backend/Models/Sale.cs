namespace Backend.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public decimal Total { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        public string? PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<SaleDetail>? Details { get; set; }
    }

    public class SaleDetail
    {
        public int Id { get; set; }
        public required int SaleId { get; set; }
        public required int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }

        // Navigation properties
        public Sale? Sale { get; set; }
        public Product? Product { get; set; }
    }
}