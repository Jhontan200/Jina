using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    // 1. Clase parcial: Solo conecta con los metadatos
    [MetadataType(typeof(DireccionesMetaData))]
    public partial class Direcciones
    {
    }

    // 2. Clase de Metadatos: Aquí van las reglas de validación
    public class DireccionesMetaData
    {
        [Required(ErrorMessage = "EL USUARIO ES OBLIGATORIO")]
        public int UsuarioID { get; set; }

        [Required(ErrorMessage = "LA ZONA DE ENTREGA ES OBLIGATORIA")]
        public int ZonaID { get; set; }

        [Required(ErrorMessage = "EL CAMPO CALLE/AVENIDA NO PUEDE ESTAR VACÍO")]
        [Display(Name = "Calle o Avenida")]
        public string Calle_Avenida { get; set; }

        [Required(ErrorMessage = "EL NÚMERO DE CASA O PUERTA ES REQUERIDO")]
        [Display(Name = "Número de Puerta")]
        public string Numero_Puerta { get; set; }

        [Required(ErrorMessage = "POR FAVOR, PROVEA UNA REFERENCIA (EJ: FRENTE AL PARQUE)")]
        [Display(Name = "Referencia de Ubicación")]
        public string Referencia { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}