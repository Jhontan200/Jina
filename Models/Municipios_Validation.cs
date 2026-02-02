using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    // 1. Clase parcial para conectar con el EDMX
    [MetadataType(typeof(MunicipiosMetadata))]
    public partial class Municipios
    {
    }

    // 2. Clase de Metadatos con tus reglas estrictas (Siguiendo el estilo de Datos_Personales)
    public class MunicipiosMetadata
    {
        [Required(ErrorMessage = "El ID del municipio es obligatorio.")]
        public int MunicipioID { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un departamento.")]
        [Display(Name = "Departamento")]
        public int DepartamentoID { get; set; }

        [Required(ErrorMessage = "El nombre del municipio es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El nombre del municipio solo puede contener letras")]
        [Display(Name = "Nombre del Municipio")]
        public string Nombre { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}