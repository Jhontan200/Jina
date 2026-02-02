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
    public class ZonasController : Controller
    {
        private LineaBellezaEntities db = new LineaBellezaEntities();

        private string ValidarAccesoAdmin()
        {
            if (Session["UsuarioID"] == null || Session["Rol"]?.ToString() != "Admin")
            {
                TempData["MensajeError"] = "Acceso restringido: Se requiere cuenta de Administrador.";
                return Url.Action("Index", "Login");
            }
            return null;
        }

        // --- MÉTODO DE VALIDACIÓN AJAX ---
        // Verifica que no exista el mismo nombre de zona dentro de una misma localidad
        [HttpGet]
        public JsonResult IsNombreDisponible(string Nombre, int LocalidadID, int? ZonaID = null)
        {
            var nombreUpper = Nombre.Trim().ToUpper();

            bool exists = db.Zonas.Any(z =>
                z.Nombre.Trim().ToUpper() == nombreUpper &&
                z.LocalidadID == LocalidadID &&
                z.Activo == true &&
                (ZonaID == null || z.ZonaID != ZonaID));

            return Json(!exists, JsonRequestBehavior.AllowGet);
        }

        // GET: Zonas
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            var zonas = db.Zonas.Include(z => z.Localidades).Where(z => z.Activo == true);
            return View(zonas.ToList());
        }

        // GET: Zonas/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Zonas zonas = db.Zonas.Find(id);
            if (zonas == null || zonas.Activo == false) return HttpNotFound();

            return View(zonas);
        }

        // GET: Zonas/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            ViewBag.DeptoList = new SelectList(db.Departamentos.Where(d => d.Activo == true), "DepartamentoID", "Nombre");
            ViewBag.MunicipiosData = db.Municipios.Where(m => m.Activo == true).ToList();
            ViewBag.LocalidadesData = db.Localidades.Where(l => l.Activo == true).ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ZonaID,LocalidadID,Nombre")] Zonas zonas)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Validar duplicado antes de guardar (Protección a nivel servidor)
            if (db.Zonas.Any(z => z.Nombre.ToUpper() == zonas.Nombre.ToUpper() && z.LocalidadID == zonas.LocalidadID && z.Activo == true))
            {
                ModelState.AddModelError("Nombre", "Esta zona ya existe en la localidad seleccionada.");
            }

            if (ModelState.IsValid)
            {
                zonas.Activo = true;
                db.Zonas.Add(zonas);
                db.SaveChanges();
                TempData["MensajeExito"] = "¡Zona registrada exitosamente!";
                return RedirectToAction("Index");
            }

            ViewBag.DeptoList = new SelectList(db.Departamentos.Where(d => d.Activo == true), "DepartamentoID", "Nombre");
            ViewBag.MunicipiosData = db.Municipios.Where(m => m.Activo == true).ToList();
            ViewBag.LocalidadesData = db.Localidades.Where(l => l.Activo == true).ToList();
            return View(zonas);
        }

        // GET: Zonas/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Zonas zonas = db.Zonas.Find(id);
            if (zonas == null || zonas.Activo == false) return HttpNotFound();

            var deptoID = zonas.Localidades?.Municipios?.DepartamentoID;
            var municipioID = zonas.Localidades?.MunicipioID;

            ViewBag.DeptoList = new SelectList(db.Departamentos.Where(d => d.Activo == true), "DepartamentoID", "Nombre", deptoID);
            ViewBag.MunicipiosData = db.Municipios.Where(m => m.Activo == true).ToList();
            ViewBag.LocalidadesData = db.Localidades.Where(l => l.Activo == true).ToList();

            // ViewBag extra para ayudar al JS a filtrar en la carga inicial de Edit
            ViewBag.MunicipioActualID = municipioID;

            return View(zonas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ZonaID,LocalidadID,Nombre,Activo")] Zonas zonas)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (db.Zonas.Any(z => z.Nombre.ToUpper() == zonas.Nombre.ToUpper() && z.LocalidadID == zonas.LocalidadID && z.ZonaID != zonas.ZonaID && z.Activo == true))
            {
                ModelState.AddModelError("Nombre", "Ya existe otra zona con este nombre en la localidad.");
            }

            if (ModelState.IsValid)
            {
                db.Entry(zonas).State = EntityState.Modified;
                db.SaveChanges();
                TempData["MensajeExito"] = "¡Zona actualizada correctamente!";
                return RedirectToAction("Index");
            }

            ViewBag.DeptoList = new SelectList(db.Departamentos.Where(d => d.Activo == true), "DepartamentoID", "Nombre");
            ViewBag.MunicipiosData = db.Municipios.Where(m => m.Activo == true).ToList();
            ViewBag.LocalidadesData = db.Localidades.Where(l => l.Activo == true).ToList();
            return View(zonas);
        }

        // GET: Zonas/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Zonas zonas = db.Zonas.Find(id);
            if (zonas == null) return HttpNotFound();

            return View(zonas);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            Zonas zonas = db.Zonas.Find(id);
            if (zonas != null)
            {
                string nombreZona = zonas.Nombre.ToUpper(); // Guardamos el nombre antes de modificar
                zonas.Activo = false;
                db.Entry(zonas).State = EntityState.Modified;
                db.SaveChanges();

                // CAMBIO AQUÍ: Usamos "Mensaje" para que coincida con tu Index.cshtml
                TempData["Mensaje"] = "LA ZONA '" + nombreZona + "' HA SIDO ELIMINADA CORRECTAMENTE.";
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