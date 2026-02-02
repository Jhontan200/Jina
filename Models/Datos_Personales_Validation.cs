using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    // 1. Clase parcial para conectar con el EDMX
    [MetadataType(typeof(Datos_PersonalesMetadata))]
    public partial class Datos_Personales
    {
    }

    // 2. Clase de Metadatos con tus reglas estrictas
    public class Datos_PersonalesMetadata
    {
        [Required(ErrorMessage = "Los nombres son obligatorios")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "Los nombres solo pueden contener letras (con o sin acentos)")]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El apellido paterno es obligatorio")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El apellido paterno solo puede contener letras")]
        [Display(Name = "Apellido Paterno")]
        public string ApellidoPaterno { get; set; }

        [Required(ErrorMessage = "El apellido materno es obligatorio")] // Lo marcamos requerido para evitar nulos
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El apellido materno solo puede contener letras")]
        [Display(Name = "Apellido Materno")]
        public string ApellidoMaterno { get; set; }

        [Required(ErrorMessage = "El CI es obligatorio")]
        [RegularExpression(@"^[0-9]{7}$", ErrorMessage = "El CI debe ser de exactamente 7 dígitos numéricos")]
        [Display(Name = "Cédula de Identidad")]
        public string CI { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [RegularExpression(@"^[0-9]{8}$", ErrorMessage = "El teléfono debe ser de exactamente 8 dígitos numéricos")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}