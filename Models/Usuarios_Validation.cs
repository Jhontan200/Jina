using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    // 1. La Clase Parcial que "extiende" la generada por el .edmx
    [MetadataType(typeof(UsuariosMetadata))]
    public partial class Usuarios
    {
        // No necesitas agregar propiedades aquí, se heredan automáticamente
    }

    // 2. La clase de Metadatos con tus reglas específicas
    public class UsuariosMetadata
    {
        [Required(ErrorMessage = "El correo es obligatorio", AllowEmptyStrings = false)]
        [StringLength(100)]
        // Regex para validar @jina.com o @gmail.com
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@((jina\.com)|(gmail\.com))$",
            ErrorMessage = "El correo debe pertenecer a los dominios @jina.com (Admin) o @gmail.com (Cliente)")]
        [Display(Name = "Correo Electrónico")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria", AllowEmptyStrings = false)]
        // Forzamos que sean EXACTAMENTE 8 caracteres (pueden ser letras, números o especiales)
        [RegularExpression(@"^.{8}$", ErrorMessage = "La contraseña debe tener exactamente 8 caracteres.")]
        [Display(Name = "Contraseña")]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio", AllowEmptyStrings = false)]
        [RegularExpression("^(Admin|Cliente)$", ErrorMessage = "Rol no válido (Admin o Cliente)")]
        public string Rol { get; set; }

        [Display(Name = "Fecha de Registro")]
        public Nullable<System.DateTime> FechaRegistro { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}