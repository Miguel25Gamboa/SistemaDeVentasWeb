using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using SistemaVentasWebb.Models;
using System.Data;
//using System.Data.SqlClient;

namespace SistemaVentasWebb.Controllers
{
    public class AccesoController : Controller
    {
        static string cadena = "Data Source=Gamboa\\SQLEXPRESS; Initial Catalog=SISTEMA_VENTASZS; Integrated Security=True; TrustServerCertificate=True";

        public ActionResult Login()
        {
            return View();
        }

        public ActionResult Registro()
        {
            return View();
        }

        public ActionResult practica()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(Usuario oUsuario)
        {
            Usuario usuarioEncontrado = null;
            string mensaje = "";

            if (ModelState.IsValid)
            {
                string claveEncriptada = ConvertirSha256(oUsuario.Clave);

                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "SELECT IdUsuario, Correo, Documento FROM Usuario WHERE Correo = @Correo AND Clave = @Clave AND Estado = 1";
                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@Correo", oUsuario.Correo);
                    cmd.Parameters.AddWithValue("@Clave", claveEncriptada);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            usuarioEncontrado = new Usuario()
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Correo = dr["Correo"].ToString(),
                                Documento = dr["Documento"].ToString()
                            };
                        }
                    }
                }

                if (usuarioEncontrado != null)
                {
                    Session["Usuario"] = usuarioEncontrado;
                    return RedirectToAction("index", "Home");
                }
                else
                {
                    mensaje = "Correo o contraseña incorrectos, o usuario inactivo.";
                }
            }
            else
            {
                mensaje = "Debe completar los campos requeridos.";
            }

            ViewData["Mensaje"] = mensaje;
            return View();
        }

        // Método para encriptar clave usuario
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
    }
}
