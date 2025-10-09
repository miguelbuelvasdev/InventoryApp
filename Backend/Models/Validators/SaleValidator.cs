using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class SaleValidator
{
    public class CreateDetail
    {
        [Required(ErrorMessage = "El ID del producto es requerido")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0")]
        public int Quantity { get; set; }
    }

    public class Create
    {
        [Required(ErrorMessage = "Se requiere al menos un detalle")]
        [MinLength(1, ErrorMessage = "Se requiere al menos un detalle")]
        public required ICollection<CreateDetail> Details { get; set; }
    }
}