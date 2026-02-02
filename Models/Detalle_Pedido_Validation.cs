using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    // 1. Clase parcial: Conecta con el modelo de EF
    [MetadataType(typeof(Detalle_PedidoMetaData))]
    public partial class Detalle_Pedido
    {
        // Se deja vacía para evitar el error: "ya contiene una definición para Activo"
    }

    // 2. Clase de Metadatos: Reglas de validación
    public class Detalle_PedidoMetaData
    {
        [Required(ErrorMessage = "EL PEDIDO ES OBLIGATORIO")]
        public int PedidoID { get; set; }

        [Required(ErrorMessage = "EL PRODUCTO ES OBLIGATORIO")]
        public int ProductoID { get; set; }

        [Required(ErrorMessage = "LA CANTIDAD ES OBLIGATORIA")]
        [Range(1, int.MaxValue, ErrorMessage = "LA CANTIDAD DEBE SER UN NÚMERO ENTERO MAYOR A 0")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "EL PRECIO UNITARIO ES OBLIGATORIO")]
        [Range(0.01, 999999.99, ErrorMessage = "EL PRECIO DEBE SER UN VALOR NUMÉRICO POSITIVO")]
        [Display(Name = "Precio Unitario")]
        public decimal PrecioUnitario { get; set; }

        [Display(Name = "Estado Registro")]
        public bool? Activo { get; set; }
    }
}