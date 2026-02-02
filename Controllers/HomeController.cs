using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Modo_Administrador_Sistema_Belleza.Models;

namespace Modo_Administrador_Sistema_Belleza.Controllers
{
    public class HomeController : Controller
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

        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            try
            {
                // 1. KPIs Principales
                ViewBag.TotalClientes = db.Usuarios.Count(u => u.Rol == "Cliente" && u.Activo == true);

                ViewBag.NuevosHoy = db.Usuarios.Count(u => u.Rol == "Cliente" &&
                                    DbFunctions.TruncateTime(u.FechaRegistro) == DbFunctions.TruncateTime(DateTime.Now));

                // Este es el que usa tu vista para la 4ta tarjeta
                ViewBag.OrdenesProcesadas = db.Pedidos.Count(p => p.EstadoPedido == "ENTREGADO");

                ViewBag.TotalProductos = db.Productos.Count(p => p.Activo == true);
                ViewBag.TotalCategorias = db.Categorias.Count(c => c.Activo == true);

                // 2. Stock Crítico
                ViewBag.StockCritico = db.Productos
                    .Include(p => p.Categorias)
                    .Where(p => p.Activo == true)
                    .OrderBy(p => p.Stock)
                    .Take(5)
                    .ToList();

                // 3. Últimos 5 Clientes
                ViewBag.UltimosClientes = db.Usuarios
                    .Include(u => u.Datos_Personales)
                    .Where(u => u.Rol == "Cliente" && u.Activo == true)
                    .OrderByDescending(u => u.FechaRegistro)
                    .Take(5)
                    .ToList();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar datos del Dashboard: " + ex.Message;
                ViewBag.OrdenesProcesadas = 0; // Aseguramos que la vista no rompa
                ViewBag.StockCritico = new List<Productos>();
                ViewBag.UltimosClientes = new List<Usuarios>();
            }

            return View();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}