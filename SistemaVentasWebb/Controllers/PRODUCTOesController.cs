using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Utils;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace SistemaVentasWebb.Controllers
{
    public class PRODUCTOesController : Controller
    {
        private readonly IProductoService _productoService;

        // Constructor
        public PRODUCTOesController()
        {
            // Usamos el ServiceLocator para obtener la instancia del servicio
            _productoService = ServiceLocator.Resolve<IProductoService>();
        }

        // GET: PRODUCTOes
        public ActionResult Index()
        {
            // Usamos el servicio para obtener todos los productos
            IEnumerable<PRODUCTO> productos = _productoService.ObtenerProductos();
            return View(productos);
        }

        // GET: PRODUCTOes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el producto por ID
            PRODUCTO producto = _productoService.ObtenerProducto(id.Value);
            if (producto == null)
            {
                return HttpNotFound();
            }

            return View(producto);
        }

        // GET: PRODUCTOes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PRODUCTOes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdProducto,Nombre,Descripcion,Estado,PrecioVenta,Stock,FechaCreacion")] PRODUCTO producto)
        {
            if (ModelState.IsValid)
            {
                // Usamos el servicio para agregar el producto
                _productoService.CrearProducto(producto);
                return RedirectToAction("Index");
            }

            return View(producto);
        }

        // GET: PRODUCTOes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el producto
            PRODUCTO producto = _productoService.ObtenerProducto(id.Value);
            if (producto == null)
            {
                return HttpNotFound();
            }

            return View(producto);
        }

        // POST: PRODUCTOes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdProducto,Nombre,Descripcion,Estado,PrecioVenta,Stock,FechaCreacion")] PRODUCTO producto)
        {
            if (ModelState.IsValid)
            {
                // Usamos el servicio para actualizar el producto
                _productoService.ActualizarProducto(producto);
                return RedirectToAction("Index");
            }

            return View(producto);
        }

        // GET: PRODUCTOes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el producto
            PRODUCTO producto = _productoService.ObtenerProducto(id.Value);
            if (producto == null)
            {
                return HttpNotFound();
            }

            return View(producto);
        }

        // POST: PRODUCTOes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Usamos el servicio para eliminar el producto
            _productoService.EliminarProducto(id);
            return RedirectToAction("Index");
        }

        // Dispose para liberar recursos
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // No es necesario llamar a Dispose en _productoService porque estamos usando un ServiceLocator
            }
            base.Dispose(disposing);
        }
    }
}
