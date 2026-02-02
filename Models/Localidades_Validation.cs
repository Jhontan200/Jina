using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    [MetadataType(typeof(LocalidadesMetadata))]
    public partial class Localidades
    {
        // Esta clase extiende el modelo generado por Entity Framework
        // permitiendo aplicar validaciones sin que se borren al actualizar el .edmx
    }

    public class LocalidadesMetadata
    {
        [Display(Name = "ID")]
        public int LocalidadID { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un municipio de origen.")]
        [Display(Name = "Municipio")]
        public int MunicipioID { get; set; }

        [Required(ErrorMessage = "El nombre de la localidad es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        [RegularExpression(@"^[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El nombre solo puede contener letras.")]
        [Display(Name = "Nombre de la Localidad")]
        public string Nombre { get; set; }

        [Display(Name = "Estado")]
        public bool Activo { get; set; }
    }
}