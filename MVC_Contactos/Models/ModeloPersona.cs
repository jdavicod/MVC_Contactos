using System.ComponentModel.DataAnnotations;

namespace MVC_Contactos.Models
{
    public class ModeloPersona
    {
        [Key]
        public int PersonaId { get; set; }

        public string Nombre { get; set; }
        public string Telefono { get; set; }

        public string Email { get; set; }
    }
}
