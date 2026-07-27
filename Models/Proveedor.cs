using System.ComponentModel.DataAnnotations;

namespace SourcingManager.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "RUC / NIT")]
        public string RucONit { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email inválido")]
        public string? Email { get; set; }

        [Phone]
        public string? Telefono { get; set; }

        public string? Direccion { get; set; }

        [Required(ErrorMessage = "Selecciona una categoría")]
        [Display(Name = "Categoría")]
        public int CategoriaProveedorId { get; set; }

        public CategoriaProveedor? CategoriaProveedor { get; set; }
    }
}
