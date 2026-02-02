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
    public class LocalidadesController : Controller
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

        // --- MÉTODO PARA VALIDACIÓN EN TIEMPO REAL (AJAX) ---
        [HttpGet]
        public JsonResult IsNombreDisponible(string Nombre, int? MunicipioID, int? LocalidadID)
        {
            if (MunicipioID == null) return Json(true, JsonRequestBehavior.AllowGet);

            bool existe = db.Localidades.Any(l => l.Nombre.Trim().ToLower() == Nombre.Trim().ToLower()
                                             && l.MunicipioID == MunicipioID
                                             && l.Activo == true
                                             && (LocalidadID == null || l.LocalidadID != LocalidadID));

            return Json(!existe, JsonRequestBehavior.AllowGet);
        }

        // --- CARGA DE LISTAS CENTRALIZADA ---
        private void CargarListasDesplegables(int? municipioId = null, int? departamentoId = null)
        {
            ViewBag.DeptoList = new SelectList(db.Departamentos.Where(d => d.Activo == true).OrderBy(d => d.Nombre), "DepartamentoID", "Nombre", departamentoId);
            ViewBag.MunicipiosData = db.Municipios.Where(m => m.Activo == true).OrderBy(m => m.Nombre).ToList();
            ViewBag.MunicipioID = new SelectList(db.Municipios.Where(m => m.Activo == true), "MunicipioID", "Nombre", municipioId);
        }

        // GET: Localidades
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var localidades = db.Localidades
                                .Include(l => l.Municipios)
                                .Where(l => l.Activo == true)
                                .OrderBy(l => l.LocalidadID)
                                .ToList();

            return View(localidades);
        }

        // GET: Localidades/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Localidades localidades = db.Localidades
                                        .Include(l => l.Municipios)
                                        .FirstOrDefault(l => l.LocalidadID == id && l.Activo == true);

            if (localidades == null) return HttpNotFound();

            return View(localidades);
        }

        // GET: Localidades/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            CargarListasDesplegables();
            return View();
        }

        // POST: Localidades/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MunicipioID,Nombre")] Localidades localidades)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            localidades.Activo = true;
            ModelState.Remove("Activo");

            if (ModelState.IsValid)
            {
                bool existe = db.Localidades.Any(l => l.Nombre.Trim().ToLower() == localidades.Nombre.Trim().ToLower() &&
                                                     l.MunicipioID == localidades.MunicipioID &&
                                                     l.Activo == true);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "ESTA LOCALIDAD YA EXISTE EN EL MUNICIPIO SELECCIONADO.");
                    CargarListasDesplegables(localidades.MunicipioID);
                    return View(localidades);
                }

                try
                {
                    db.Localidades.Add(localidades);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "¡LOCALIDAD '" + localidades.Nombre.ToUpper() + "' REGISTRADA CON ÉXITO!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            CargarListasDesplegables(localidades.MunicipioID);
            return View(localidades);
        }

        // GET: Localidades/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Localidades localidades = db.Localidades
                                        .Include(l => l.Municipios)
                                        .FirstOrDefault(l => l.LocalidadID == id && l.Activo == true);

            if (localidades == null) return HttpNotFound();

            int? deptoID = localidades.Municipios?.DepartamentoID;
            CargarListasDesplegables(localidades.MunicipioID, deptoID);

            return View(localidades);
        }

        // POST: Localidades/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "LocalidadID,MunicipioID,Nombre,Activo")] Localidades localidades)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                bool existe = db.Localidades.Any(l => l.Nombre.Trim().ToLower() == localidades.Nombre.Trim().ToLower() &&
                                                     l.MunicipioID == localidades.MunicipioID &&
                                                     l.Activo == true &&
                                                     l.LocalidadID != localidades.LocalidadID);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "EL NOMBRE YA ESTÁ EN USO PARA ESTE MUNICIPIO.");
                    var muni = db.Municipios.Find(localidades.MunicipioID);
                    CargarListasDesplegables(localidades.MunicipioID, muni?.DepartamentoID);
                    return View(localidades);
                }

                try
                {
                    db.Entry(localidades).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "¡DATOS DE '" + localidades.Nombre.ToUpper() + "' ACTUALIZADOS CORRECTAMENTE!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                }
            }

            var mErr = db.Municipios.Find(localidades.MunicipioID);
            CargarListasDesplegables(localidades.MunicipioID, mErr?.DepartamentoID);
            return View(localidades);
        }

        // GET: Localidades/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Localidades localidades = db.Localidades
                                        .Include(l => l.Municipios)
                                        .FirstOrDefault(l => l.LocalidadID == id && l.Activo == true);

            if (localidades == null) return HttpNotFound();

            return View(localidades);
        }

        // POST: Localidades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            Localidades localidades = db.Localidades.Find(id);
            if (localidades != null)
            {
                string nombreGuardado = localidades.Nombre.ToUpper();
                localidades.Activo = false;
                db.Entry(localidades).State = EntityState.Modified;
                db.SaveChanges();

                // Mensaje en ÁMBAR para el Index (Usa "Mensaje" para advertencias/eliminaciones)
                TempData["Mensaje"] = "LA LOCALIDAD '" + nombreGuardado + "' HA SIDO ELIMINADA.";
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