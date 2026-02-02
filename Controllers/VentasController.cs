using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Modo_Administrador_Sistema_Belleza.Models;

namespace Modo_Administrador_Sistema_Belleza.Controllers
{
    public class VentasController : Controller
    {
        private LineaBellezaEntities db = new LineaBellezaEntities();

        private string ValidarAccesoAdmin()
        {
            if (Session["UsuarioID"] == null || Session["Rol"]?.ToString() != "Admin")
            {
                TempData["MensajeError"] = "Acceso restringido: Inicie sesión con una cuenta de Administrador.";
                TempData.Keep("MensajeError");
                return Url.Action("Index", "Login");
            }
            return null;
        }

        // ==========================================
        // VISTAS PRINCIPALES
        // ==========================================

        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var pedidos = db.Pedidos
                .Include(p => p.Usuarios.Datos_Personales)
                .Include(p => p.Pagos)
                .Where(p => p.Activo == true)
                .OrderBy(p => p.PedidoID) // <--- Aquí usamos PedidoID
                .ToList();

            var listaVentas = pedidos.Select(p => {
                var datos = p.Usuarios.Datos_Personales.FirstOrDefault(d => d.Activo == true);
                return new Gestion_VentasVM
                {
                    Pedido = p,
                    NombreClienteCompleto = datos != null ? $"{datos.Nombres} {datos.ApellidoPaterno} {datos.ApellidoMaterno}" : "N/A",
                    DocumentoIdentidad = datos != null ? datos.CI : "S/CI",
                    Pago = p.Pagos.FirstOrDefault(pg => pg.Activo == true)
                };
            }).ToList();

            return View(listaVentas);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarEstado(int pedidoId, string nuevoEstado)
        {
            // Cambiamos 'Pedido' por 'Pedidos'
            var pedido = db.Pedidos.Find(pedidoId);
            if (pedido != null)
            {
                pedido.EstadoPedido = nuevoEstado;
                db.Entry(pedido).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                TempData["MensajeExito"] = $"Pedido #{pedidoId} actualizado a {nuevoEstado}";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarEstadoPago(int pedidoId, string nuevoEstado)
        {
            // Cambiamos 'Pago' por 'Pagos' y buscamos por PedidoID
            var pago = db.Pagos.FirstOrDefault(p => p.PedidoID == pedidoId);
            if (pago != null)
            {
                pago.EstadoPago = nuevoEstado;
                db.Entry(pago).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                TempData["MensajeExito"] = $"Pago del Pedido #{pedidoId} marcado como {nuevoEstado}";
            }
            else
            {
                TempData["MensajeError"] = "No se encontró registro de pago para este pedido.";
            }
            return RedirectToAction("Index");
        }
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            ViewBag.Categorias = db.Categorias.Where(c => c.Activo == true).ToList();
            ViewBag.Departamentos = db.Departamentos.ToList();
            return View();
        }

        public ActionResult Details(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var pedido = db.Pedidos
                .Include(p => p.Usuarios.Datos_Personales)
                .Include(p => p.Direcciones.Zonas.Localidades.Municipios.Departamentos)
                .Include(p => p.Detalle_Pedido.Select(d => d.Productos))
                .Include(p => p.Pagos.Select(pg => pg.Metodos_Pago))
                .FirstOrDefault(p => p.PedidoID == id && p.Activo == true);

            if (pedido == null) return HttpNotFound();

            var datosPersona = pedido.Usuarios.Datos_Personales.FirstOrDefault(d => d.Activo == true);
            var pagoActivo = pedido.Pagos.FirstOrDefault(pg => pg.Activo == true);

            return View(new Gestion_VentasVM
            {
                Pedido = pedido,
                Direccion = pedido.Direcciones,
                Pago = pagoActivo,
                Detalles = pedido.Detalle_Pedido.Where(d => d.Activo == true).ToList(),
                NombreClienteCompleto = datosPersona != null
                    ? $"{datosPersona.Nombres} {datosPersona.ApellidoPaterno} {datosPersona.ApellidoMaterno}"
                    : "Desconocido",
                DocumentoIdentidad = datosPersona != null ? datosPersona.CI : "S/CI",
                UsuarioID = pedido.UsuarioID
            });
        }

        public ActionResult Edit(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var pedido = db.Pedidos
                .Include(p => p.Usuarios.Datos_Personales)
                .Include(p => p.Direcciones.Zonas.Localidades.Municipios.Departamentos)
                .Include(p => p.Detalle_Pedido.Select(dp => dp.Productos))
                .Include(p => p.Pagos)
                .FirstOrDefault(p => p.PedidoID == id && p.Activo == true);

            if (pedido == null) return HttpNotFound();

            ViewBag.Categorias = db.Categorias.Where(c => c.Activo == true).ToList();
            ViewBag.Departamentos = db.Departamentos.ToList();
            ViewBag.MetodosPago = db.Metodos_Pago.ToList();

            var datosPersona = pedido.Usuarios.Datos_Personales.FirstOrDefault(d => d.Activo == true);

            return View(new Gestion_VentasVM
            {
                Pedido = pedido,
                Direccion = pedido.Direcciones,
                Pago = pedido.Pagos.FirstOrDefault(pg => pg.Activo == true),
                Detalles = pedido.Detalle_Pedido.Where(d => d.Activo == true).ToList(),
                NombreClienteCompleto = datosPersona != null ? $"{datosPersona.Nombres} {datosPersona.ApellidoPaterno} {datosPersona.ApellidoMaterno}" : "N/A",
                DocumentoIdentidad = datosPersona != null ? datosPersona.CI : "S/CI",
                UsuarioID = pedido.UsuarioID
            });
        }

        [HttpGet]
        public JsonResult BuscarCliente(string ci)
        {
            var clientes = db.Datos_Personales
                .Where(d => d.CI.Contains(ci) &&
                            d.Activo == true &&
                            d.Usuarios.Rol == "Cliente")
                .Select(d => new {
                    d.UsuarioID,
                    NombreCompleto = d.Nombres + " " + d.ApellidoPaterno + " " + d.ApellidoMaterno,
                    d.CI
                }).Take(5).ToList();
            return Json(clientes, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ObtenerProductos(int? categoriaId)
        {
            var productos = db.Productos
                .Where(p => p.Activo == true && (!categoriaId.HasValue || p.CategoriaID == categoriaId))
                .Select(p => new {
                    p.ProductoID,
                    NombreProducto = p.Nombre,
                    p.Precio,
                    p.Stock,
                    ImagenUrl = p.ImagenUrl
                }).ToList();
            return Json(productos, JsonRequestBehavior.AllowGet);
        }

        [HttpGet] public JsonResult ObtenerMunicipios(int departamentoId) => Json(db.Municipios.Where(m => m.DepartamentoID == departamentoId).Select(m => new { m.MunicipioID, NombreMunicipio = m.Nombre }).ToList(), JsonRequestBehavior.AllowGet);
        [HttpGet] public JsonResult ObtenerLocalidades(int municipioId) => Json(db.Localidades.Where(l => l.MunicipioID == municipioId).Select(l => new { l.LocalidadID, l.Nombre }).ToList(), JsonRequestBehavior.AllowGet);
        [HttpGet] public JsonResult ObtenerZonas(int localidadId) => Json(db.Zonas.Where(z => z.LocalidadID == localidadId).Select(z => new { z.ZonaID, NombreZona = z.Nombre }).ToList(), JsonRequestBehavior.AllowGet);

        [HttpPost]
        public JsonResult FinalizarVenta(VentaProcesarDTO datos)
        {
            if (datos == null || datos.Carrito == null || !datos.Carrito.Any())
                return Json(new { success = false, mensaje = "El carrito está vacío o los datos son inválidos." });

            using (var transaccion = db.Database.BeginTransaction())
            {
                try
                {
                    Direcciones dir = new Direcciones
                    {
                        UsuarioID = datos.UsuarioID,
                        ZonaID = datos.ZonaID,
                        Calle_Avenida = datos.Calle_Avenida,
                        Numero_Puerta = datos.Numero_Puerta,
                        Referencia = datos.Referencia,
                        Activo = true
                    };
                    db.Direcciones.Add(dir);
                    db.SaveChanges();

                    decimal totalCalculado = 0;
                    List<Detalle_Pedido> listaDetalles = new List<Detalle_Pedido>();

                    foreach (var item in datos.Carrito)
                    {
                        var prod = db.Productos.Find(item.ProductoID);
                        if (prod == null) throw new Exception("Producto no encontrado.");
                        if (prod.Stock < item.Cantidad) throw new Exception($"Stock insuficiente para {prod.Nombre}.");

                        totalCalculado += (prod.Precio * item.Cantidad);
                        listaDetalles.Add(new Detalle_Pedido
                        {
                            ProductoID = item.ProductoID,
                            Cantidad = item.Cantidad,
                            PrecioUnitario = prod.Precio,
                            Activo = true
                        });
                        prod.Stock -= item.Cantidad;
                    }

                    Pedidos ped = new Pedidos
                    {
                        UsuarioID = datos.UsuarioID,
                        DireccionID = dir.DireccionID,
                        Fecha = DateTime.Now,
                        Total = totalCalculado,
                        EstadoPedido = "PROCESANDO",
                        Activo = true
                    };
                    db.Pedidos.Add(ped);
                    db.SaveChanges();

                    foreach (var det in listaDetalles)
                    {
                        det.PedidoID = ped.PedidoID;
                        db.Detalle_Pedido.Add(det);
                    }

                    var metEfectivo = db.Metodos_Pago.FirstOrDefault(m => m.Nombre.Contains("Efectivo"));
                    var metPaypal = db.Metodos_Pago.FirstOrDefault(m => m.Nombre.Contains("PayPal"));
                    bool esEfectivo = (datos.MetodoPagoID == 1 || (metEfectivo != null && datos.MetodoPagoID == metEfectivo.MetodoPagoID));

                    Pagos pago = new Pagos
                    {
                        PedidoID = ped.PedidoID,
                        MetodoPagoID = esEfectivo ? (metEfectivo?.MetodoPagoID ?? 1) : (metPaypal?.MetodoPagoID ?? 2),
                        MontoPagado = totalCalculado,
                        FechaPago = DateTime.Now,
                        PayPalOrderID = esEfectivo ? null : datos.PayPalOrderID,
                        TransaccionID = esEfectivo ? null : datos.TransaccionID,
                        EstadoPago = esEfectivo ? "PENDIENTE" : "PAGADO",
                        Activo = true
                    };
                    db.Pagos.Add(pago);

                    db.SaveChanges();
                    transaccion.Commit();

                    // --- TempData añadido para Éxito en Registro ---
                    TempData["MensajeExito"] = "¡Venta registrada exitosamente!";

                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    return Json(new { success = false, mensaje = "Error: " + ex.Message });
                }
            }
        }

        [HttpPost]
        public JsonResult ActualizarVenta(VentaEditarDTO datos)
        {
            if (datos == null || datos.Carrito == null)
                return Json(new { success = false, mensaje = "Datos insuficientes." });

            using (var transaccion = db.Database.BeginTransaction())
            {
                try
                {
                    var pedido = db.Pedidos.Include(p => p.Detalle_Pedido).FirstOrDefault(p => p.PedidoID == datos.PedidoID);
                    if (pedido == null) throw new Exception("El pedido no existe.");

                    var direccion = db.Direcciones.Find(pedido.DireccionID);
                    var pago = db.Pagos.FirstOrDefault(p => p.PedidoID == datos.PedidoID && p.Activo == true);

                    foreach (var detViejo in pedido.Detalle_Pedido.Where(d => d.Activo == true))
                    {
                        var prod = db.Productos.Find(detViejo.ProductoID);
                        if (prod != null) prod.Stock += detViejo.Cantidad;
                        detViejo.Activo = false;
                    }

                    decimal nuevoTotal = 0;
                    if (datos.EstadoPedido != "CANCELADO")
                    {
                        foreach (var item in datos.Carrito)
                        {
                            var prod = db.Productos.Find(item.ProductoID);
                            if (prod == null) throw new Exception($"El producto ID {item.ProductoID} no existe.");
                            if (prod.Stock < item.Cantidad) throw new Exception($"Stock insuficiente para {prod.Nombre}.");

                            prod.Stock -= item.Cantidad;
                            nuevoTotal += (prod.Precio * item.Cantidad);

                            db.Detalle_Pedido.Add(new Detalle_Pedido
                            {
                                PedidoID = pedido.PedidoID,
                                ProductoID = item.ProductoID,
                                Cantidad = item.Cantidad,
                                PrecioUnitario = prod.Precio,
                                Activo = true
                            });
                        }
                    }
                    else
                    {
                        nuevoTotal = pedido.Total;
                    }

                    pedido.UsuarioID = datos.UsuarioID;
                    pedido.Total = nuevoTotal;
                    pedido.EstadoPedido = datos.EstadoPedido;

                    if (direccion != null)
                    {
                        direccion.ZonaID = datos.ZonaID;
                        direccion.Calle_Avenida = datos.Calle_Avenida;
                        direccion.Numero_Puerta = datos.Numero_Puerta;
                        direccion.Referencia = datos.Referencia;
                    }

                    if (pago != null)
                    {
                        pago.MetodoPagoID = datos.MetodoPagoID;
                        pago.MontoPagado = nuevoTotal;
                        pago.EstadoPago = (datos.EstadoPedido == "CANCELADO") ? "CANCELADO" : datos.EstadoPago;
                    }

                    db.SaveChanges();
                    transaccion.Commit();

                    // --- TempData añadido para Éxito en Edición ---
                    TempData["MensajeExito"] = "Venta actualizada correctamente.";

                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    return Json(new { success = false, mensaje = "Error crítico: " + ex.Message });
                }
            }
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var pedido = db.Pedidos
                .Include(p => p.Usuarios.Datos_Personales)
                .Include(p => p.Detalle_Pedido.Select(d => d.Productos))
                .Include(p => p.Pagos.Select(pg => pg.Metodos_Pago))
                .FirstOrDefault(p => p.PedidoID == id && p.Activo == true);

            if (pedido == null) return HttpNotFound();

            var direccionCompleta = db.Direcciones
                .Include(d => d.Zonas.Localidades.Municipios.Departamentos)
                .FirstOrDefault(d => d.DireccionID == pedido.DireccionID);

            var datosPersona = pedido.Usuarios.Datos_Personales.FirstOrDefault(d => d.Activo == true);

            return View(new Gestion_VentasVM
            {
                Pedido = pedido,
                Direccion = direccionCompleta,
                Pago = pedido.Pagos.FirstOrDefault(pg => pg.Activo == true),
                Detalles = pedido.Detalle_Pedido.Where(d => d.Activo == true).ToList(),
                NombreClienteCompleto = datosPersona != null ? $"{datosPersona.Nombres} {datosPersona.ApellidoPaterno}" : "N/A",
                DocumentoIdentidad = datosPersona != null ? datosPersona.CI : "S/CI"
            });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            using (var transaccion = db.Database.BeginTransaction())
            {
                try
                {
                    var pedido = db.Pedidos
                        .Include(p => p.Detalle_Pedido)
                        .Include(p => p.Pagos)
                        .FirstOrDefault(p => p.PedidoID == id);

                    if (pedido == null) return HttpNotFound();

                    if (pedido.Detalle_Pedido != null)
                    {
                        foreach (var detalle in pedido.Detalle_Pedido.ToList())
                        {
                            var producto = db.Productos.Find(detalle.ProductoID);
                            if (producto != null)
                            {
                                producto.Stock += detalle.Cantidad;
                                db.Entry(producto).State = EntityState.Modified;
                            }
                            detalle.Activo = false;
                            db.Entry(detalle).State = EntityState.Modified;
                        }
                    }

                    if (pedido.Pagos != null)
                    {
                        foreach (var pago in pedido.Pagos.ToList())
                        {
                            pago.Activo = false;
                            pago.EstadoPago = "RECHAZADO";
                            db.Entry(pago).State = EntityState.Modified;
                        }
                    }

                    pedido.Activo = false;
                    pedido.EstadoPedido = "CANCELADO";
                    db.Entry(pedido).State = EntityState.Modified;

                    db.Configuration.ValidateOnSaveEnabled = false;
                    db.SaveChanges();
                    db.Configuration.ValidateOnSaveEnabled = true;

                    transaccion.Commit();
                    TempData["MensajeExito"] = "La venta ha sido anulada y el stock se ha actualizado correctamente.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    Exception inner = ex;
                    while (inner.InnerException != null) { inner = inner.InnerException; }
                    TempData["MensajeError"] = "Error al procesar la anulación: " + inner.Message;
                    return RedirectToAction("Delete", new { id = id });
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    // ==========================================
    // DTOs
    // ==========================================

    public class VentaProcesarDTO
    {
        public int UsuarioID { get; set; }
        public int ZonaID { get; set; }
        public string Calle_Avenida { get; set; }
        public string Numero_Puerta { get; set; }
        public string Referencia { get; set; }
        public decimal TotalPedido { get; set; }
        public int MetodoPagoID { get; set; }
        public string PayPalOrderID { get; set; }
        public string TransaccionID { get; set; }
        public List<CarritoItemDTO> Carrito { get; set; }
    }

    public class VentaEditarDTO
    {
        public int PedidoID { get; set; }
        public int UsuarioID { get; set; }
        public string EstadoPedido { get; set; }
        public int ZonaID { get; set; }
        public string Calle_Avenida { get; set; }
        public string Numero_Puerta { get; set; }
        public string Referencia { get; set; }
        public int MetodoPagoID { get; set; }
        public string EstadoPago { get; set; }
        public List<CarritoItemDTO> Carrito { get; set; }
    }

    public class CarritoItemDTO
    {
        public int ProductoID { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}