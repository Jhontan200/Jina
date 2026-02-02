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
    public class MunicipiosController : Controller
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
        public JsonResult IsNombreDisponible(string Nombre, int? DepartamentoID, int? MunicipioID)
        {
            // Si falta el departamento, no podemos validar duplicados aún
            if (DepartamentoID == null) return Json(true, JsonRequestBehavior.AllowGet);

            bool existe = db.Municipios.Any(m => m.Nombre.Trim().ToLower() == Nombre.Trim().ToLower()
                                             && m.DepartamentoID == DepartamentoID
                                             && m.Activo == true
                                             && (MunicipioID == null || m.MunicipioID != MunicipioID));

            // Retorna false si ya existe (para que el cliente sepa que no está disponible)
            return Json(!existe, JsonRequestBehavior.AllowGet);
        }

        // --- MÉTODO AUXILIAR PARA CARGAR EL SELECTOR ---
        private void CargarDepartamentos(int? seleccionado = null)
        {
            var departamentos = db.Departamentos
                                  .Where(d => d.Activo == true)
                                  .OrderBy(d => d.Nombre)
                                  .ToList();
            ViewBag.DeptoList = new SelectList(departamentos, "DepartamentoID", "Nombre", seleccionado);
        }

        // GET: Municipios
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var municipios = db.Municipios
                               .Include(m => m.Departamentos)
                               .Where(m => m.Activo == true)
                               .OrderBy(m => m.MunicipioID)
                               .ToList();

            return View(municipios);
        }

        // GET: Municipios/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Municipios municipios = db.Municipios.Include(m => m.Departamentos)
                                      .FirstOrDefault(m => m.MunicipioID == id && m.Activo == true);
            if (municipios == null) return HttpNotFound();

            return View(municipios);
        }

        // GET: Municipios/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            CargarDepartamentos();
            return View();
        }

        // POST: Municipios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DepartamentoID,Nombre")] Municipios municipios)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            municipios.Activo = true;
            ModelState.Remove("Activo");
            ModelState.Remove("MunicipioID");

            if (ModelState.IsValid)
            {
                bool existe = db.Municipios.Any(m => m.Nombre.Trim().ToLower() == municipios.Nombre.Trim().ToLower() &&
                                               m.DepartamentoID == municipios.DepartamentoID &&
                                               m.Activo == true);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "ESTE MUNICIPIO YA EXISTE EN EL DEPARTAMENTO SELECCIONADO.");
                    CargarDepartamentos(municipios.DepartamentoID);
                    return View(municipios);
                }

                try
                {
                    db.Municipios.Add(municipios);
                    db.SaveChanges();

                    TempData["MensajeExito"] = "¡MUNICIPIO '" + municipios.Nombre.ToUpper() + "' REGISTRADO CON ÉXITO!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            CargarDepartamentos(municipios.DepartamentoID);
            return View(municipios);
        }

        // GET: Municipios/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Municipios municipios = db.Municipios.FirstOrDefault(m => m.MunicipioID == id && m.Activo == true);
            if (municipios == null) return HttpNotFound();

            CargarDepartamentos(municipios.DepartamentoID);
            return View(municipios);
        }

        // POST: Municipios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MunicipioID,DepartamentoID,Nombre,Activo")] Municipios municipios)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                bool existe = db.Municipios.Any(m => m.Nombre.Trim().ToLower() == municipios.Nombre.Trim().ToLower() &&
                                               m.DepartamentoID == municipios.DepartamentoID &&
                                               m.Activo == true &&
                                               m.MunicipioID != municipios.MunicipioID);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "EL NOMBRE YA ESTÁ EN USO PARA ESTE DEPARTAMENTO.");
                    CargarDepartamentos(municipios.DepartamentoID);
                    return View(municipios);
                }

                try
                {
                    db.Entry(municipios).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["MensajeExito"] = "¡DATOS DE '" + municipios.Nombre.ToUpper() + "' ACTUALIZADOS CORRECTAMENTE!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                }
            }

            CargarDepartamentos(municipios.DepartamentoID);
            return View(municipios);
        }

        // GET: Municipios/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Municipios municipios = db.Municipios.Include(m => m.Departamentos)
                                      .FirstOrDefault(m => m.MunicipioID == id && m.Activo == true);
            if (municipios == null) return HttpNotFound();

            return View(municipios);
        }

        // POST: Municipios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            Municipios municipios = db.Municipios.Find(id);
            if (municipios != null)
            {
                string nombreGuardado = municipios.Nombre.ToUpper();
                municipios.Activo = false;
                db.Entry(municipios).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Mensaje"] = "EL MUNICIPIO '" + nombreGuardado + "' HA SIDO ELIMINADO.";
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