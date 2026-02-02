using System.ComponentModel.DataAnnotations;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingrese un formato de correo válido")]
        [Display(Name = "Correo Electrónico")]
        public string Username { get; set; } // Lo dejamos como Username para no romper tu vista, pero validamos como Email

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }

        [Display(Name = "Recordarme")]
        public bool RememberMe { get; set; }
    }
}