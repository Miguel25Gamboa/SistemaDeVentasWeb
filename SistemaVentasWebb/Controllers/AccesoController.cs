using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Utils;
using System.Linq;
using System.Web.Mvc;

namespace SistemaVentasWebb.Controllers
{
    public class AccesoController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        // Constructor
        public AccesoController()
        {
            _usuarioService = ServiceLocator.Resolve<IUsuarioService>();
        }

        // GET: Acceso/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Acceso/Login
        [HttpPost]
        [ValidateAntiForgeryToken] // Asegúrate de validar el token de antifalsificación
        public ActionResult Login(string correo, string clave)
        {
            // Verificación si los campos de correo y clave están vacíos
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(clave))
            {
                ModelState.AddModelError("", "Correo y clave son requeridos.");
                return View();
            }

            if (ModelState.IsValid)
            {
                // Encriptar la clave antes de compararla (si estás usando SHA256)
                string claveEncriptada = ConvertirSha256(clave);

                // Depuración: Mostrar los datos recibidos
                System.Diagnostics.Debug.WriteLine($"Correo: {correo}, Clave: {claveEncriptada}");

                // Usamos el servicio para verificar el usuario
                var usuario = _usuarioService.ObtenerUsuarios()
                    .FirstOrDefault(u => u.Correo == correo && u.Clave == claveEncriptada);

                // Depuración: Verificar si el usuario se encontró
                if (usuario != null)
                {
                    // Si el usuario es encontrado, se guarda en la sesión
                    Session["Usuario"] = usuario;
                    return RedirectToAction("Index", "Home"); // Redirigir a la página principal después del login
                }
                else
                {
                    // Si el usuario no se encuentra, agregar error al ModelState
                    ModelState.AddModelError("", "Correo o clave incorrectos.");
                }
            }
            return View();
        }

        // GET: Acceso/Logout
        public ActionResult Logout()
        {
            Session.Clear();  // Limpiar la sesión
            return RedirectToAction("Login");  // Redirigir al login
        }

        // Método para encriptar clave usuario (SHA-256)
        public static string ConvertirSha256(string texto)
        {
            // Usar el algoritmo SHA-256 para encriptar la contraseña
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(texto));
                return string.Concat(bytes.Select(b => b.ToString("x2")));
            }
        }
    }
}
