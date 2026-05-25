using System.ComponentModel.DataAnnotations;

namespace _6toTarea2.Models
{
    public class ClienteModel
    {
        public int id { get; set; }
        [Display(Name = "Nombres")]
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres 100")]
        [Required(ErrorMessage = "Campo requerido")]
        public string Nombres { get; set; }
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres 100")]
        [Required(ErrorMessage = "Campo requerido")]
        public string Apellidos { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public string Direccion { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        [MaxLength(17, ErrorMessage = "Máximo número de caracteres 17")]
        [MinLength(9, ErrorMessage = "Mínimo número de caracteres 9")]
        public string Telefono { get; set; }
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public string Correo { get; set; }
    }
}
