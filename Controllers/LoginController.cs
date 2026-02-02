using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Modo_Administrador_Sistema_Belleza.Models;

namespace Modo_Administrador_Sistema_Belleza.Controllers
{
    public class LoginController : Controller
    {
        // 1. Instanciamos tu base de datos real
        private LineaBellezaEntities db = new LineaBellezaEntities();

        [HttpGet]
        public ActionResult Index()
        {
            // ACTUALIZACIÓN: Solo redirigimos si hay sesión activa Y NO hay un mensaje de error pendiente.
            if (Session["UsuarioID"] != null && TempData["MensajeError"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 2. Buscamos el usuario por Correo y Password
                var usuario = db.Usuarios.FirstOrDefault(u =>
                    u.Correo.ToLower() == model.Username.ToLower() &&
                    u.PasswordHash == model.Password &&
                    u.Activo == true);

                if (usuario != null)
                {
                    // 3. VALIDACIÓN DE ROL: Solo permitimos Administradores
                    if (usuario.Rol.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        // Guardamos datos importantes en la Sesión
                        Session["UsuarioID"] = usuario.UsuarioID;
                        Session["Rol"] = usuario.Rol;
                        Session["Correo"] = usuario.Correo;

                        // Intentamos sacar el nombre real de Datos_Personales si existe
                        var datos = db.Datos_Personales.FirstOrDefault(d => d.UsuarioID == usuario.UsuarioID);

                        // --- ACTUALIZACIÓN PARA EL SIDEBAR (Nombre + Apellido Paterno) ---
                        if (datos != null)
                        {
                            Session["Nombres"] = datos.Nombres;
                            Session["ApellidoPaterno"] = datos.ApellidoPaterno;

                            // Esta es la línea clave: Concatenamos para que el Layout pueda hacer el .Split(' ')
                            Session["Nombre"] = $"{datos.Nombres} {datos.ApellidoPaterno}";
                        }
                        else
                        {
                            Session["Nombres"] = "Admin";
                            Session["ApellidoPaterno"] = "User";
                            Session["Nombre"] = "Admin User";
                        }
                        // ---------------------------------------------------------------

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Acceso denegado: Esta consola es solo para Administradores.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Correo o contraseña incorrectos.");
                }
            }

            return View(model);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}