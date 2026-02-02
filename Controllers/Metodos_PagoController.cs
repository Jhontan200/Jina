using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Modo_Administrador_Sistema_Belleza.Models;

namespace Modo_Administrador_Sistema_Belleza.Controllers
{
    public class Metodos_PagoController : Controller
    {
        private LineaBellezaEntities db = new LineaBellezaEntities();

        // --- MÉTODO AUXILIAR: Seguridad de Acceso ---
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

        // --- VALIDACIÓN REMOTA (AJAX) ---
        [HttpGet]
        public JsonResult IsNombreDisponible(string Nombre, int? MetodoPagoID)
        {
            if (Session["UsuarioID"] == null) return Json(false, JsonRequestBehavior.AllowGet);

            bool existe = db.Metodos_Pago.Any(m => m.Nombre.Trim().ToLower() == Nombre.Trim().ToLower()
                                             && m.Activo == true
                                             && (MetodoPagoID == null || m.MetodoPagoID != MetodoPagoID));

            return Json(!existe, JsonRequestBehavior.AllowGet);
        }

        // GET: Metodos_Pago
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var listaActivos = db.Metodos_Pago
                                 .Where(m => m.Activo == true)
                                 .OrderBy(m => m.MetodoPagoID)
                                 .ToList();

            return View(listaActivos);
        }

        // GET: Metodos_Pago/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Metodos_Pago metodos_Pago = db.Metodos_Pago.FirstOrDefault(m => m.MetodoPagoID == id && m.Activo == true);
            if (metodos_Pago == null) return HttpNotFound();

            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            return View();
        }

        // POST: Metodos_Pago/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre")] Metodos_Pago metodos_Pago)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Forzamos valores de sistema
            metodos_Pago.Activo = true;
            ModelState.Remove("Activo");
            ModelState.Remove("MetodoPagoID");

            if (ModelState.IsValid)
            {
                bool existe = db.Metodos_Pago.Any(m => m.Nombre.Trim().ToLower() == metodos_Pago.Nombre.Trim().ToLower()
                                                 && m.Activo == true);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "ESTE MÉTODO DE PAGO YA EXISTE.");
                    return View(metodos_Pago);
                }

                try
                {
                    db.Metodos_Pago.Add(metodos_Pago);
                    db.SaveChanges();

                    TempData["MensajeExito"] = "¡MÉTODO '" + metodos_Pago.Nombre.ToUpper() + "' REGISTRADO!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Metodos_Pago metodos_Pago = db.Metodos_Pago.FirstOrDefault(m => m.MetodoPagoID == id && m.Activo == true);
            if (metodos_Pago == null) return HttpNotFound();

            return View(metodos_Pago);
        }

        // POST: Metodos_Pago/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MetodoPagoID,Nombre,Activo")] Metodos_Pago metodos_Pago)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                bool existe = db.Metodos_Pago.Any(m => m.Nombre.Trim().ToLower() == metodos_Pago.Nombre.Trim().ToLower()
                                                 && m.Activo == true
                                                 && m.MetodoPagoID != metodos_Pago.MetodoPagoID);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "EL NOMBRE YA ESTÁ EN USO.");
                    return View(metodos_Pago);
                }

                db.Entry(metodos_Pago).State = EntityState.Modified;
                db.SaveChanges();

                TempData["MensajeExito"] = "¡DATOS ACTUALIZADOS CORRECTAMENTE!";
                return RedirectToAction("Index");
            }
            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Metodos_Pago metodos_Pago = db.Metodos_Pago.FirstOrDefault(m => m.MetodoPagoID == id && m.Activo == true);
            if (metodos_Pago == null) return HttpNotFound();

            return View(metodos_Pago);
        }

        // POST: Metodos_Pago/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int MetodoPagoID)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            Metodos_Pago metodos_Pago = db.Metodos_Pago.Find(MetodoPagoID);
            if (metodos_Pago != null)
            {
                string nombreMetodo = metodos_Pago.Nombre.ToUpper();
                metodos_Pago.Activo = false; // Eliminación lógica
                db.Entry(metodos_Pago).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Mensaje"] = "EL MÉTODO '" + nombreMetodo + "' HA SIDO ELIMINADO.";
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}