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
    public class CategoriasController : Controller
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
        public JsonResult IsNombreDisponible(string Nombre, int? CategoriaID)
        {
            if (Session["UsuarioID"] == null) return Json(false, JsonRequestBehavior.AllowGet);

            bool existe = db.Categorias.Any(c => c.Nombre.Trim().ToLower() == Nombre.Trim().ToLower()
                                             && c.Activo == true
                                             && (CategoriaID == null || c.CategoriaID != CategoriaID));

            return Json(!existe, JsonRequestBehavior.AllowGet);
        }

        // GET: Categorias
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var listaActivos = db.Categorias
                                 .Where(c => c.Activo == true)
                                 .OrderBy(c => c.CategoriaID)
                                 .ToList();

            return View(listaActivos);
        }

        // GET: Categorias/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorias categoria = db.Categorias.FirstOrDefault(c => c.CategoriaID == id && c.Activo == true);
            if (categoria == null) return HttpNotFound();

            return View(categoria);
        }

        // GET: Categorias/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            return View();
        }

        // POST: Categorias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Descripcion")] Categorias categorias)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Forzamos valores de sistema
            categorias.Activo = true;
            ModelState.Remove("Activo");
            ModelState.Remove("CategoriaID");

            if (ModelState.IsValid)
            {
                bool existe = db.Categorias.Any(c => c.Nombre.Trim().ToLower() == categorias.Nombre.Trim().ToLower()
                                                 && c.Activo == true);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "ESTA CATEGORÍA YA EXISTE EN EL SISTEMA.");
                    return View(categorias);
                }

                try
                {
                    db.Categorias.Add(categorias);
                    db.SaveChanges();

                    TempData["MensajeExito"] = "¡CATEGORÍA '" + categorias.Nombre.ToUpper() + "' REGISTRADA CON ÉXITO!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            return View(categorias);
        }

        // GET: Categorias/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorias categoria = db.Categorias.FirstOrDefault(c => c.CategoriaID == id && c.Activo == true);
            if (categoria == null) return HttpNotFound();

            return View(categoria);
        }

        // POST: Categorias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CategoriaID,Nombre,Descripcion,Activo")] Categorias categorias)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                bool existe = db.Categorias.Any(c => c.Nombre.Trim().ToLower() == categorias.Nombre.Trim().ToLower()
                                                 && c.Activo == true
                                                 && c.CategoriaID != categorias.CategoriaID);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "EL NOMBRE YA ESTÁ SIENDO USADO POR OTRA CATEGORÍA.");
                    return View(categorias);
                }

                db.Entry(categorias).State = EntityState.Modified;
                db.SaveChanges();

                TempData["MensajeExito"] = "¡DATOS DE '" + categorias.Nombre.ToUpper() + "' ACTUALIZADOS CORRECTAMENTE!";
                return RedirectToAction("Index");
            }
            return View(categorias);
        }

        // GET: Categorias/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorias categoria = db.Categorias.FirstOrDefault(c => c.CategoriaID == id && c.Activo == true);
            if (categoria == null) return HttpNotFound();

            return View(categoria);
        }

        // POST: Categorias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int CategoriaID)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            Categorias categoria = db.Categorias.Find(CategoriaID);
            if (categoria != null)
            {
                string nombreGuardado = categoria.Nombre.ToUpper();
                categoria.Activo = false; // Eliminación lógica
                db.Entry(categoria).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Mensaje"] = "LA CATEGORÍA '" + nombreGuardado + "' HA SIDO ELIMINADA CORRECTAMENTE.";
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