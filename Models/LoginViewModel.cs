using System.ComponentModel.DataAnnotations;

namespace proyecto_programacion.Models
{
    public class LoginViewModel
    {
        [Required]
        
        public string Usuario { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
