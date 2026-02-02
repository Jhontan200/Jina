using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Modo_Administrador_Sistema_Belleza.Models;
using Modo_Administrador_Sistema_Belleza.ViewModels;

namespace Modo_Administrador_Sistema_Belleza.Controllers
{
    public class GestionUsuariosController : Controller
    {
        private LineaBellezaEntities db = new LineaBellezaEntities();

        // MÉTODO AUXILIAR: Valida que exista sesión y que sea Admin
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

        // GET: GestionUsuarios
        public ActionResult Index(string rol = "")
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // 1. Cargamos TODOS los usuarios activos (sin filtrar por rol todavía)
            var usuarios = db.Usuarios
                             .Include(u => u.Datos_Personales)
                             .Where(u => u.Activo == true)
                             .ToList();

            // 2. Pasamos el rol a la vista solo para que el JS sepa qué pestaña abrir al cargar
            ViewBag.CurrentRol = rol;

            return View(usuarios);
        }

        // GET: GestionUsuarios/Details/5
        public ActionResult Details(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var usuario = db.Usuarios.Include(u => u.Datos_Personales).FirstOrDefault(u => u.UsuarioID == id);
            if (usuario == null) return HttpNotFound();

            var modelo = new UsuarioRegistroVM
            {
                Usuario = usuario,
                DatosPersonales = usuario.Datos_Personales.FirstOrDefault() ?? new Datos_Personales()
            };
            return View(modelo);
        }

        // GET: GestionUsuarios/Create
        public ActionResult Create(string rol = "Cliente")
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var modelo = new UsuarioRegistroVM();
            modelo.Usuario.Rol = rol;
            return View("Create", modelo);
        }

        [HttpGet]
        public JsonResult VerificarCI(string ci)
        {
            if (Session["UsuarioID"] == null) return Json(false, JsonRequestBehavior.AllowGet);
            bool existe = db.Datos_Personales.Any(d => d.CI == ci);
            return Json(!existe, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UsuarioRegistroVM modelo)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (string.IsNullOrWhiteSpace(modelo.PasswordTemporal))
            {
                ModelState.AddModelError("PasswordTemporal", "La contraseña es obligatoria para nuevos registros.");
            }

            if (modelo.Usuario != null)
            {
                modelo.Usuario.PasswordHash = modelo.PasswordTemporal;
            }
            ModelState.Remove("Usuario.PasswordHash");

            if (ModelState.IsValid)
            {
                string correo = modelo.Usuario.Correo.Trim().ToLower();
                string rol = modelo.Usuario.Rol;
                bool esDominioJina = correo.EndsWith("@jina.com");

                // Validaciones de dominio corporativo
                if (rol.Equals("Admin", StringComparison.OrdinalIgnoreCase) && !esDominioJina)
                {
                    ModelState.AddModelError("Usuario.Correo", "Los administradores deben usar el dominio @jina.com");
                    return View("Create", modelo);
                }

                if (rol.Equals("Cliente", StringComparison.OrdinalIgnoreCase) && esDominioJina)
                {
                    ModelState.AddModelError("Usuario.Correo", "Los clientes no pueden usar el dominio corporativo @jina.com");
                    return View("Create", modelo);
                }

                using (var dbContextTransaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        if (db.Datos_Personales.Any(d => d.CI == modelo.DatosPersonales.CI))
                        {
                            ModelState.AddModelError("DatosPersonales.CI", "ESTE NÚMERO DE CI YA ESTÁ REGISTRADO.");
                            return View("Create", modelo);
                        }

                        if (db.Usuarios.Any(u => u.Correo == modelo.Usuario.Correo))
                        {
                            ModelState.AddModelError("Usuario.Correo", "Este correo electrónico ya está en uso.");
                            return View("Create", modelo);
                        }

                        var nuevoUsuario = modelo.Usuario;
                        nuevoUsuario.FechaRegistro = DateTime.Now;
                        nuevoUsuario.Activo = true;
                        db.Usuarios.Add(nuevoUsuario);
                        db.SaveChanges();

                        var datosPers = modelo.DatosPersonales;
                        datosPers.UsuarioID = nuevoUsuario.UsuarioID;
                        datosPers.Activo = true;
                        db.Datos_Personales.Add(datosPers);
                        db.SaveChanges();

                        dbContextTransaction.Commit();
                        TempData["MensajeExito"] = $"¡USUARIO '{datosPers.Nombres.ToUpper()} {datosPers.ApellidoPaterno.ToUpper()}' REGISTRADO CON ÉXITO!";
                        return RedirectToAction("Index", new { rol = nuevoUsuario.Rol });
                    }
                    catch (Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        string msg = ex.InnerException?.InnerException?.Message ?? ex.Message;
                        ModelState.AddModelError("", "Error en base de datos: " + msg);
                    }
                }
            }
            return View("Create", modelo);
        }

        // GET: GestionUsuarios/Edit/5
        public ActionResult Edit(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var usuario = db.Usuarios.Include(u => u.Datos_Personales).FirstOrDefault(u => u.UsuarioID == id);
            if (usuario == null) return HttpNotFound();

            var modelo = new UsuarioRegistroVM
            {
                Usuario = usuario,
                DatosPersonales = usuario.Datos_Personales.FirstOrDefault() ?? new Datos_Personales()
            };
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UsuarioRegistroVM modelo)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            ModelState.Remove("PasswordTemporal");
            ModelState.Remove("ConfirmarPassword");
            ModelState.Remove("Usuario.PasswordHash");

            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        var usuarioDB = db.Usuarios.Find(modelo.Usuario.UsuarioID);
                        var datosDB = db.Datos_Personales.Find(modelo.DatosPersonales.DatosID);

                        if (usuarioDB == null || datosDB == null)
                        {
                            ModelState.AddModelError("", "Registro no encontrado.");
                            return View(modelo);
                        }

                        int idLogueado = Convert.ToInt32(Session["UsuarioID"]);
                        if (usuarioDB.UsuarioID == idLogueado && modelo.Usuario.Rol != "Admin")
                        {
                            ModelState.AddModelError("Usuario.Rol", "No puedes cambiar tu propio rol de Administrador.");
                            return View(modelo);
                        }

                        if (db.Datos_Personales.Any(d => d.CI == modelo.DatosPersonales.CI && d.DatosID != modelo.DatosPersonales.DatosID))
                        {
                            ModelState.AddModelError("DatosPersonales.CI", "Este CI ya está registrado por otro usuario.");
                            return View(modelo);
                        }

                        // Actualización de datos
                        datosDB.Nombres = modelo.DatosPersonales.Nombres;
                        datosDB.ApellidoPaterno = modelo.DatosPersonales.ApellidoPaterno;
                        datosDB.ApellidoMaterno = modelo.DatosPersonales.ApellidoMaterno;
                        datosDB.CI = modelo.DatosPersonales.CI;
                        datosDB.Telefono = modelo.DatosPersonales.Telefono;

                        if (usuarioDB.UsuarioID != idLogueado)
                        {
                            usuarioDB.Rol = modelo.Usuario.Rol;
                        }

                        if (!string.IsNullOrEmpty(modelo.PasswordTemporal))
                        {
                            if (modelo.PasswordTemporal != modelo.ConfirmarPassword)
                            {
                                ModelState.AddModelError("ConfirmarPassword", "Las contraseñas no coinciden.");
                                return View(modelo);
                            }
                            usuarioDB.PasswordHash = modelo.PasswordTemporal;
                        }

                        usuarioDB.FechaRegistro = DateTime.Now;

                        db.Entry(usuarioDB).State = EntityState.Modified;
                        db.Entry(datosDB).State = EntityState.Modified;
                        db.SaveChanges();
                        transaction.Commit();

                        TempData["MensajeExito"] = $"¡DATOS DE '{datosDB.Nombres.ToUpper()}' ACTUALIZADOS CORRECTAMENTE!";
                        return RedirectToAction("Index", new { rol = usuarioDB.Rol });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                    }
                }
            }
            return View(modelo);
        }

        // GET: GestionUsuarios/Delete/5
        public ActionResult Delete(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var usuario = db.Usuarios.Include(u => u.Datos_Personales).FirstOrDefault(u => u.UsuarioID == id);
            if (usuario == null) return HttpNotFound();

            if (id == Convert.ToInt32(Session["UsuarioID"]))
            {
                TempData["MensajeError"] = "Operación no permitida: No puedes eliminar tu propia cuenta.";
                return RedirectToAction("Index", new { rol = usuario.Rol });
            }

            var modelo = new UsuarioRegistroVM
            {
                Usuario = usuario,
                DatosPersonales = usuario.Datos_Personales.FirstOrDefault() ?? new Datos_Personales()
            };
            return View(modelo);
        }

        // POST: GestionUsuarios/DeleteConfirmed
        // CORRECCIÓN: Se elimina ActionName("Delete") para que coincida con el formulario de la Vista
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);
            if (id == Convert.ToInt32(Session["UsuarioID"]))
            {
                TempData["MensajeError"] = "OPERACIÓN DENEGADA: NO PUEDES ELIMINAR TU PROPIA CUENTA.";
                return RedirectToAction("Index");
            }
            string nombreParaMensaje = "USUARIO";
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var usuarioDB = db.Usuarios.Find(id);
                    var datosDB = db.Datos_Personales.FirstOrDefault(d => d.UsuarioID == id);

                    if (usuarioDB == null) return HttpNotFound();

                    // SOFT DELETE: Desactivación lógica
                    usuarioDB.Activo = false;
                    if (datosDB != null)
                    {
                        nombreParaMensaje = $"{datosDB.Nombres} {datosDB.ApellidoPaterno}";
                        datosDB.Activo = false;
                        db.Entry(datosDB).State = EntityState.Modified;
                    }

                    db.Entry(usuarioDB).State = EntityState.Modified;
                    db.SaveChanges();
                    transaction.Commit();

                    TempData["Mensaje"] = $"EL USUARIO '{nombreParaMensaje.ToUpper()}' HA SIDO ELIMINADO CORRECTAMENTE.";
                    return RedirectToAction("Index", new { rol = usuarioDB.Rol });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["MensajeError"] = "Error al desactivar: " + ex.Message;
                    return RedirectToAction("Index");
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { db.Dispose(); }
            base.Dispose(disposing);
        }
    }
}