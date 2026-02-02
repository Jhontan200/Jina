using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    [MetadataType(typeof(Metodos_Pago_Validation))]
    public partial class Metodos_Pago
    {
        // Esta clase une el modelo de EF con las validaciones
    }

    public class Metodos_Pago_Validation
    {
        [Required(ErrorMessage = "El nombre del método de pago es obligatorio.", AllowEmptyStrings = false)]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres.")]
        // Validación para que solo acepte letras y espacios (evitando números o símbolos en el nombre del método)
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ]+(\s[a-zA-ZáéíóúÁÉÍÓÚñÑ]+)*$",
            ErrorMessage = "El nombre debe contener solo letras y no puede empezar ni terminar con espacios.")]
        public string Nombre { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}