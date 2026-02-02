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
    public class ProductosController : Controller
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

        // GET: Productos
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Orden ascendente por ID y filtrado de activos
            var productos = db.Productos
                              .Include(p => p.Categorias)
                              .Where(p => p.Activo == true)
                              .OrderBy(p => p.ProductoID)
                              .ToList();

            return View(productos);
        }

        // GET: Productos/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Productos productos = db.Productos.FirstOrDefault(p => p.ProductoID == id && p.Activo == true);
            if (productos == null) return HttpNotFound();

            return View(productos);
        }

        // GET: Productos/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Solo cargamos categorías activas para el DropDown
            ViewBag.CategoriaID = new SelectList(db.Categorias.Where(c => c.Activo == true), "CategoriaID", "Nombre");
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Descripcion,Marca,Precio,Stock,ImagenUrl,CategoriaID")] Productos productos)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Forzamos estado activo
            productos.Activo = true;
            ModelState.Remove("Activo");

            if (ModelState.IsValid)
            {
                // Validación de nombre duplicado
                bool existe = db.Productos.Any(p => p.Nombre.Trim().ToLower() == productos.Nombre.Trim().ToLower() && p.Activo == true);

                if (existe)
                {
                    ModelState.AddModelError("Nombre", "ESTE PRODUCTO YA EXISTE EN EL SISTEMA.");
                }
                else
                {
                    try
                    {
                        db.Productos.Add(productos);
                        db.SaveChanges();
                        TempData["MensajeExito"] = "¡PRODUCTO '" + productos.Nombre.ToUpper() + "' REGISTRADO CON ÉXITO!";
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                    }
                }
            }

            ViewBag.CategoriaID = new SelectList(db.Categorias.Where(c => c.Activo == true), "CategoriaID", "Nombre", productos.CategoriaID);
            return View(productos);
        }

        // GET: Productos/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Productos productos = db.Productos.FirstOrDefault(p => p.ProductoID == id && p.Activo == true);
            if (productos == null) return HttpNotFound();

            ViewBag.CategoriaID = new SelectList(db.Categorias.Where(c => c.Activo == true), "CategoriaID", "Nombre", productos.CategoriaID);
            return View(productos);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductoID,Nombre,Descripcion,Marca,Precio,Stock,ImagenUrl,CategoriaID,Activo")] Productos productos)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                // Validación de duplicado excluyendo el registro actual
                bool existe = db.Productos.Any(p => p.Nombre.Trim().ToLower() == productos.Nombre.Trim().ToLower()
                                                 && p.Activo == true
                                                 && p.ProductoID != productos.ProductoID);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "EL NOMBRE YA ESTÁ EN USO POR OTRO PRODUCTO.");
                }
                else
                {
                    db.Entry(productos).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "¡DATOS DE '" + productos.Nombre.ToUpper() + "' ACTUALIZADOS CORRECTAMENTE!";
                    return RedirectToAction("Index");
                }
            }

            ViewBag.CategoriaID = new SelectList(db.Categorias.Where(c => c.Activo == true), "CategoriaID", "Nombre", productos.CategoriaID);
            return View(productos);
        }

        // GET: Productos/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Productos productos = db.Productos.FirstOrDefault(p => p.ProductoID == id && p.Activo == true);
            if (productos == null) return HttpNotFound();

            return View(productos);
        }

        // POST: Productos/Delete/5
        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id) // Cambia ProductoID por id
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            Productos productos = db.Productos.Find(id);
            if (productos != null)
            {
                string nombreProducto = productos.Nombre.ToUpper();

                // SOFT DELETE
                productos.Activo = false;

                db.Entry(productos).State = EntityState.Modified;
                db.SaveChanges();

                TempData["MensajeExito"] = "EL PRODUCTO '" + nombreProducto + "' HA SIDO ELIMINADO CORRECTAMENTE.";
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