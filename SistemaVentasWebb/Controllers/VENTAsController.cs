using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Utils;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace SistemaVentasWebb.Controllers
{
    public class VENTAsController : Controller
    {
        private readonly IVentaService _ventaService;

        // Constructor
        public VENTAsController()
        {
            // Usamos el ServiceLocator para obtener la instancia del servicio
            _ventaService = ServiceLocator.Resolve<IVentaService>();
        }

        // GET: VENTAs
        public ActionResult Index()
        {
            // Usamos el servicio para obtener todas las ventas
            IEnumerable<VENTA> ventas = _ventaService.ObtenerVentas();
            return View(ventas);
        }

        // GET: VENTAs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener la venta por ID
            VENTA venta = _ventaService.ObtenerVenta(id.Value);
            if (venta == null)
            {
                return HttpNotFound();
            }

            return View(venta);
        }

        // GET: VENTAs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: VENTAs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdVenta,IdCliente,FechaVenta,Total")] VENTA venta)
        {
            if (ModelState.IsValid)
            {
                // Usamos el servicio para agregar la venta
                _ventaService.CrearVenta(venta);
                return RedirectToAction("Index");
            }

            return View(venta);
        }

        // GET: VENTAs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener la venta
            VENTA venta = _ventaService.ObtenerVenta(id.Value);
            if (venta == null)
            {
                return HttpNotFound();
            }

            return View(venta);
        }

        // POST: VENTAs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdVenta,IdCliente,FechaVenta,Total")] VENTA venta)
        {
            if (ModelState.IsValid)
            {
                // Usamos el servicio para actualizar la venta
                _ventaService.ActualizarVenta(venta);
                return RedirectToAction("Index");
            }

            return View(venta);
        }

        // GET: VENTAs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener la venta
            VENTA venta = _ventaService.ObtenerVenta(id.Value);
            if (venta == null)
            {
                return HttpNotFound();
            }

            return View(venta);
        }

        // POST: VENTAs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Usamos el servicio para eliminar la venta
            _ventaService.EliminarVenta(id);
            return RedirectToAction("Index");
        }

        // Dispose para liberar recursos
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // No es necesario llamar a Dispose en _ventaService porque estamos usando un ServiceLocator
            }
            base.Dispose(disposing);
        }
    }
}
