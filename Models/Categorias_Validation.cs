using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    [MetadataType(typeof(Categorias_Validation))]
    public partial class Categorias
    {
    }

    public class Categorias_Validation
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.", AllowEmptyStrings = false)]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ]+(\s[a-zA-ZáéíóúÁÉÍÓÚñÑ]+)*$",
            ErrorMessage = "El nombre debe contener solo letras y no puede estar vacío o empezar con espacios.")]
        public string Nombre { get; set; }

        [StringLength(250, ErrorMessage = "La descripción no puede exceder los 250 caracteres.")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}