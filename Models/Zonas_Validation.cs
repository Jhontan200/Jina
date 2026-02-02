using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    [MetadataType(typeof(ZonasMetaData))]
    public partial class Zonas
    {
        // Esta clase queda vacía, sirve para vincular el MetadataType
    }

    public class ZonasMetaData
    {
        [Display(Name = "ID Zona")]
        public int ZonaID { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una Localidad o Barrio de pertenencia.")]
        [Display(Name = "Localidad / Barrio")]
        public int LocalidadID { get; set; }

        [Required(ErrorMessage = "El nombre de la zona es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        [Display(Name = "Nombre de la Zona / UV")]
        public string Nombre { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}