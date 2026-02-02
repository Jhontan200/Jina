using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    [MetadataType(typeof(PedidosMetaData))]
    public partial class Pedidos
    {
        // Clase parcial vacía (recomendado con EF Database First)
    }

    public class PedidosMetaData
    {
        [Required(ErrorMessage = "EL USUARIO ES OBLIGATORIO")]
        public int UsuarioID { get; set; }

        [Required(ErrorMessage = "LA DIRECCIÓN DE ENTREGA ES OBLIGATORIA")]
        public int DireccionID { get; set; }

        [Required(ErrorMessage = "LA FECHA ES REQUERIDA")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "EL MONTO TOTAL ES OBLIGATORIO")]
        [Range(0.01, 99999999.99, ErrorMessage = "EL TOTAL DEBE SER UN VALOR NUMÉRICO POSITIVO")]
        public decimal Total { get; set; }

        [Required(ErrorMessage = "EL ESTADO DEL PEDIDO ES REQUERIDO")]
        [RegularExpression(
            @"^(CANCELADO|ENTREGADO|ENVIADO|PROCESANDO)$",
            ErrorMessage = "EL ESTADO DEL PEDIDO NO ES VÁLIDO"
        )]
        public string EstadoPedido { get; set; }
        [Display(Name = "Estado Registro")]
        public bool? Activo { get; set; }
    }
}