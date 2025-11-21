using System.ComponentModel.DataAnnotations;

namespace WebAppiMonterrosales.Models
{
    public class Empleado
    {
        [Key]
        public int Id_Empleado { get; set; }
        public required string Id_Aerolinea { get; set; }
        public required string Nombre { get; set; }
        public required string Rol { get; set; }
        public required string Correo { get; set; }
        public string? Telefono { get; set; }
    }
}
