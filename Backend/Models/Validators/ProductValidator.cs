using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class ProductValidator
{
    public class Create
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "La descripción es requerida")]
        public required string Description { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "El stock inicial es requerido")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "El stock mínimo es requerido")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo")]
        public int MinimumStock { get; set; }

        [StringLength(50, ErrorMessage = "La categoría no puede exceder los 50 caracteres")]
        public string? Category { get; set; }

        [StringLength(50, ErrorMessage = "El SKU no puede exceder los 50 caracteres")]
        public string? SKU { get; set; }
    }

    public class Update
    {
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string? Name { get; set; }

        public string? Description { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que 0")]
        public decimal? Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int? Stock { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo")]
        public int? MinimumStock { get; set; }

        [StringLength(50, ErrorMessage = "La categoría no puede exceder los 50 caracteres")]
        public string? Category { get; set; }

        [StringLength(50, ErrorMessage = "El SKU no puede exceder los 50 caracteres")]
        public string? SKU { get; set; }
    }
}