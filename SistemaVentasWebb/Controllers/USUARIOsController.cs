using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;
using SistemaVentasWebb;
using System.Security.Cryptography;
using System.Text;
using SistemaVentasWebb.Utils;

namespace SistemaVentasWebb.Controllers
{
    public class USUARIOsController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IRolService _rolService;

        // Constructor
        public USUARIOsController()
        {
            // Usamos el ServiceLocator para obtener la instancia del servicio
            _usuarioService = ServiceLocator.Resolve<IUsuarioService>();
            _rolService = ServiceLocator.Resolve<IRolService>();  // Resolver el servicio de roles
        }

        // GET: USUARIOs
        public ActionResult Index()
        {
            // Usamos el servicio para obtener todos los usuarios
            IEnumerable<USUARIO> usuarios = _usuarioService.ObtenerUsuarios();
            return View(usuarios);
        }

        // GET: USUARIOs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el usuario por ID
            USUARIO usuario = _usuarioService.ObtenerUsuario(id.Value);
            if (usuario == null)
            {
                return HttpNotFound();
            }

            return View(usuario);
        }

        // GET: USUARIOs/Create
        public ActionResult Create()
        {
            // Obtener los roles desde el servicio
            var roles = _rolService.ObtenerRoles();  // Obtener roles desde el servicio

            // Pasar los roles a la vista
            ViewData["IdRol"] = new SelectList(roles, "IdRol", "Descripcion");

            return View();
        }

        // POST: USUARIOs/Create
        [HttpPost]
        [ValidateAntiForgeryToken] // Asegúrate de que se incluya el token de seguridad
        public ActionResult Create([Bind(Include = "IdUsuario,Correo,Clave,Documento,IdRol")] USUARIO usuario)
        {
            if (ModelState.IsValid)
            {
                // Encriptar la contraseña antes de almacenarla (usando tu método SHA256)
                usuario.Clave = ConvertirSha256(usuario.Clave);

                // Usamos el servicio para agregar el usuario
                _usuarioService.CrearUsuario(usuario);
                return RedirectToAction("Index");
            }

            // Si ocurre un error, pasa nuevamente los roles a la vista
            var roles = _rolService.ObtenerRoles();
            ViewData["IdRol"] = new SelectList(roles, "IdRol", "Descripcion", usuario.IdRol);
            return View(usuario);
        }

        // Método para encriptar la clave (contraseña) usando SHA256
        public static string ConvertirSha256(string texto)
        {
            StringBuilder Sb = new StringBuilder();
            using (SHA256 hash = SHA256.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(texto));

                foreach (byte b in result)
                {
                    Sb.Append(b.ToString("x2"));
                }
            }
            return Sb.ToString();
        }

        // GET: USUARIOs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el usuario
            USUARIO usuario = _usuarioService.ObtenerUsuario(id.Value);
            if (usuario == null)
            {
                return HttpNotFound();
            }

            // Obtener los roles para mostrarlos en el formulario de edición
            var roles = _rolService.ObtenerRoles();
            ViewData["IdRol"] = new SelectList(roles, "IdRol", "Descripcion", usuario.IdRol);

            return View(usuario);
        }

        // POST: USUARIOs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdUsuario,Correo,Clave,Documento,IdRol,NombreCompleto")] USUARIO usuario)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(usuario.Clave))
                {
                    usuario.Clave = ConvertirSha256(usuario.Clave);
                }

                _usuarioService.ActualizarUsuario(usuario);
                return RedirectToAction("Index");
            }

            var roles = _rolService.ObtenerRoles();
            ViewData["IdRol"] = new SelectList(roles, "IdRol", "Descripcion", usuario.IdRol);
            return View(usuario);
        }


        // GET: USUARIOs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usamos el servicio para obtener el usuario
            USUARIO usuario = _usuarioService.ObtenerUsuario(id.Value);
            if (usuario == null)
            {
                return HttpNotFound();
            }

            return View(usuario);
        }

        // POST: USUARIOs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken] // Asegúrate de que se incluya el token de seguridad
        public ActionResult DeleteConfirmed(int id)
        {
            // Usamos el servicio para eliminar el usuario
            _usuarioService.EliminarUsuario(id);
            return RedirectToAction("Index");
        }

        // Dispose para liberar recursos
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // No es necesario llamar a Dispose en _usuarioService porque estamos usando un ServiceLocator
            }
            base.Dispose(disposing);
        }
    }
}
