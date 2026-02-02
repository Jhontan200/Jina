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
    public class DepartamentosController : Controller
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
        public JsonResult IsNombreDisponible(string Nombre, int? DepartamentoID)
        {
            if (Session["UsuarioID"] == null) return Json(false, JsonRequestBehavior.AllowGet);

            bool existe = db.Departamentos.Any(d => d.Nombre.Trim().ToLower() == Nombre.Trim().ToLower()
                                                 && d.Activo == true
                                                 && (DepartamentoID == null || d.DepartamentoID != DepartamentoID));

            return Json(!existe, JsonRequestBehavior.AllowGet);
        }

        // GET: Departamentos
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // .OrderBy ordena de menor a mayor (1, 2, 3...)
            var listaActivos = db.Departamentos
                                 .Where(d => d.Activo == true)
                                 .OrderBy(d => d.DepartamentoID)
                                 .ToList();

            return View(listaActivos);
        }

        // GET: Departamentos/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Departamentos depto = db.Departamentos.FirstOrDefault(d => d.DepartamentoID == id && d.Activo == true);
            if (depto == null) return HttpNotFound();

            return View(depto);
        }

        // GET: Departamentos/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            return View();
        }

        // POST: Departamentos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre")] Departamentos departamentos)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Forzamos valores de sistema
            departamentos.Activo = true;
            ModelState.Remove("Activo");
            ModelState.Remove("DepartamentoID");

            if (ModelState.IsValid)
            {
                bool existe = db.Departamentos.Any(d => d.Nombre.Trim().ToLower() == departamentos.Nombre.Trim().ToLower()
                                                     && d.Activo == true);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "ESTE DEPARTAMENTO YA EXISTE EN EL SISTEMA.");
                    return View(departamentos);
                }

                try
                {
                    db.Departamentos.Add(departamentos);
                    db.SaveChanges();

                    TempData["MensajeExito"] = "¡DEPARTAMENTO '" + departamentos.Nombre.ToUpper() + "' REGISTRADO CON ÉXITO!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            return View(departamentos);
        }

        // GET: Departamentos/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Departamentos depto = db.Departamentos.FirstOrDefault(d => d.DepartamentoID == id && d.Activo == true);
            if (depto == null) return HttpNotFound();

            return View(depto);
        }

        // POST: Departamentos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DepartamentoID,Nombre,Activo")] Departamentos departamentos)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                bool existe = db.Departamentos.Any(d => d.Nombre.Trim().ToLower() == departamentos.Nombre.Trim().ToLower()
                                                     && d.Activo == true
                                                     && d.DepartamentoID != departamentos.DepartamentoID);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "EL NOMBRE YA ESTÁ SIENDO USADO POR OTRO DEPARTAMENTO.");
                    return View(departamentos);
                }

                db.Entry(departamentos).State = EntityState.Modified;
                db.SaveChanges();

                TempData["MensajeExito"] = "¡DATOS DE '" + departamentos.Nombre.ToUpper() + "' ACTUALIZADOS CORRECTAMENTE!";
                return RedirectToAction("Index");
            }
            return View(departamentos);
        }

        // GET: Departamentos/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Departamentos depto = db.Departamentos.FirstOrDefault(d => d.DepartamentoID == id && d.Activo == true);
            if (depto == null) return HttpNotFound();

            return View(depto);
        }

        // POST: Departamentos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int DepartamentoID)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            Departamentos depto = db.Departamentos.Find(DepartamentoID);
            if (depto != null)
            {
                string nombreGuardado = depto.Nombre.ToUpper();
                depto.Activo = false;
                db.Entry(depto).State = EntityState.Modified;
                db.SaveChanges();

                // Notificación color ÁMBAR
                TempData["Mensaje"] = "EL DEPARTAMENTO '" + nombreGuardado + "' HA SIDO ELIMINADO CORRECTAMENTE.";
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