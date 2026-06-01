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
        [Display(Name = "Fecha de Nacimiento")]
        [Required(ErrorMessage = "El campo es requerido")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }
        [MaxLength(20, ErrorMessage = "El máximo número de caracteres es 20")]
        public string Genero { get; set; }
        [Display(Name = "Documento de Identidad")]
        [MaxLength(20, ErrorMessage = "El máximo número de caracteres es 20")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string DocumentoIdentidad { get; set; }
        [Display(Name = "Fecha de Registro")]
        [Required(ErrorMessage = "El campo es requerido")]
        [DataType(DataType.Date)]
        public DateTime FechaRegistro { get; set; }
    }
}
