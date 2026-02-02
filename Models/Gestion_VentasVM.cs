using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    public class Gestion_VentasVM
    {
        // --- 1. MODELOS DE BASE DE DATOS (Objetos Completos) ---

        // El pedido principal (ID, Fecha, Total, Estado)
        public Pedidos Pedido { get; set; }

        // La dirección donde se debe entregar (Calle, Zona, Referencia)
        public Direcciones Direccion { get; set; }

        // El registro del pago (Monto, Metodo, TransaccionID)
        public Pagos Pago { get; set; }

        // La lista de productos comprados en ese pedido
        public List<Detalle_Pedido> Detalles { get; set; }


        // --- 2. PROPIEDADES DE APOYO (Para la tabla del Index y Edición) ---

        // Aquí guardaremos el CI que viene de la tabla 'Datos_Personales'
        public string DocumentoIdentidad { get; set; }

        // Aquí guardaremos Nombres + Apellidos ya unidos
        public string NombreClienteCompleto { get; set; }

        // Opcional: Para mostrar el nombre de la zona directamente
        public string NombreZona { get; set; }

        // NUEVO: Propiedad para identificar al usuario actual en la edición
        public int UsuarioID { get; set; }
    }
}