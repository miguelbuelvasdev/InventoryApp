namespace Backend.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public required int SupplierId { get; set; }
        public decimal Total { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Supplier? Supplier { get; set; }
        public ICollection<PurchaseDetail>? Details { get; set; }
    }

    public class PurchaseDetail
    {
        public int Id { get; set; }
        public required int PurchaseId { get; set; }
        public required int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }

        // Navigation properties
        public Purchase? Purchase { get; set; }
        public Product? Product { get; set; }
    }
}