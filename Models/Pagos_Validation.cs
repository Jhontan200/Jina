using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    // 1. Clase parcial: Conexión con el modelo autogenerado
    [MetadataType(typeof(PagosMetaData))]
    public partial class Pagos
    {
        // Se mantiene vacía para evitar conflictos con EF
    }

    // 2. Clase de Metadatos
    public class PagosMetaData
    {
        [Required(ErrorMessage = "EL PEDIDO ES OBLIGATORIO")]
        public int PedidoID { get; set; }

        [Required(ErrorMessage = "EL MÉTODO DE PAGO ES OBLIGATORIO")]
        public int MetodoPagoID { get; set; }

        [Display(Name = "Orden de PayPal")]
        public string PayPalOrderID { get; set; }

        [Display(Name = "ID de Transacción")]
        public string TransaccionID { get; set; }

        [Required(ErrorMessage = "EL ESTADO DEL PAGO ES REQUERIDO")]
        [RegularExpression(
            @"^(PAGADO|PENDIENTE|RECHAZADO)$",
            ErrorMessage = "EL ESTADO DEL PAGO NO ES VÁLIDO"
        )]
        public string EstadoPago { get; set; }

        [Required(ErrorMessage = "EL MONTO PAGADO ES OBLIGATORIO")]
        [Range(0.01, 99999999.99, ErrorMessage = "EL MONTO DEBE SER UN VALOR NUMÉRICO POSITIVO")]
        public decimal MontoPagado { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? FechaPago { get; set; }

        [Display(Name = "Estado Registro")]
        public bool? Activo { get; set; }
    }
}