using System.ComponentModel.DataAnnotations;

namespace SourcingManager.Models
{
    public class CategoriaProveedor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Proveedor>? Proveedores { get; set; }
    }
}
