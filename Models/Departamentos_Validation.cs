using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    [MetadataType(typeof(DepartamentosMetaData))]
    public partial class Departamentos
    {
    }

    public class DepartamentosMetaData
    {
        // AllowEmptyStrings = false: No permite ""
        // El validador por defecto de ASP.NET ya maneja el null con Required
        [Required(ErrorMessage = "El nombre del departamento es obligatorio.", AllowEmptyStrings = false)]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        // La expresión regular también ayuda: requiere al menos un carácter que no sea espacio al inicio
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ]+(\s[a-zA-ZáéíóúÁÉÍÓÚñÑ]+)*$",
            ErrorMessage = "El nombre debe contener solo letras y no puede estar vacío o empezar con espacios.")]
        public string Nombre { get; set; }

        // Para tipos booleanos que pueden ser null, si quieres que siempre sea true o false:
        [Required(ErrorMessage = "El estado de activación es obligatorio.")]
        public Nullable<bool> Activo { get; set; }
    }
}