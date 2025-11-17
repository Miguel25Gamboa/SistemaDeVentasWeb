using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Utils;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace SistemaVentasWebb.Controllers
{
    public class CLIENTEsController : Controller
    {
        private readonly IClienteService _clienteService;

        // Constructor
        public CLIENTEsController()
        {
            // Usamos el ServiceLocator para obtener la instancia del servicio
            _clienteService = ServiceLocator.Resolve<IClienteService>();
        }

        // GET: CLIENTEs
        public ActionResult Index()
        {
            // Usamos el servicio para obtener todos los clientes
            IEnumerable<CLIENTE> clientes = _clienteService.ObtenerClientes();
            return View(clientes);
        }

        // GET: CLIENTEs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el cliente por ID
            CLIENTE cliente = _clienteService.ObtenerCliente(id.Value);
            if (cliente == null)
            {
                return HttpNotFound();
            }

            return View(cliente);
        }

        // GET: CLIENTEs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CLIENTEs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdCliente,Nombre,Correo,Telefono,Direccion")] CLIENTE cliente)
        {
            if (ModelState.IsValid)
            {
                // Usamos el servicio para agregar el cliente
                _clienteService.CrearCliente(cliente);
                return RedirectToAction("Index");
            }

            return View(cliente);
        }

        // GET: CLIENTEs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el cliente
            CLIENTE cliente = _clienteService.ObtenerCliente(id.Value);
            if (cliente == null)
            {
                return HttpNotFound();
            }

            return View(cliente);
        }

        // POST: CLIENTEs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdCliente,Nombre,Correo,Telefono,Direccion")] CLIENTE cliente)
        {
            if (ModelState.IsValid)
            {
                // Usamos el servicio para actualizar el cliente
                _clienteService.ActualizarCliente(cliente);
                return RedirectToAction("Index");
            }

            return View(cliente);
        }

        // GET: CLIENTEs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el cliente
            CLIENTE cliente = _clienteService.ObtenerCliente(id.Value);
            if (cliente == null)
            {
                return HttpNotFound();
            }

            return View(cliente);
        }

        // POST: CLIENTEs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Usamos el servicio para eliminar el cliente
            _clienteService.EliminarCliente(id);
            return RedirectToAction("Index");
        }

        // Dispose para liberar recursos
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // No es necesario llamar a Dispose en _clienteService porque estamos usando un ServiceLocator
            }
            base.Dispose(disposing);
        }
    }
}
