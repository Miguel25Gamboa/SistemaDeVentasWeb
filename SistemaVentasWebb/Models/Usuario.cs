using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SistemaVentasWebb.Models
{
	public class Usuario
	{
        public int IdUsuario { get; set; }

       
        public string Correo { get; set; }

    
        public string Clave { get; set; }

       
        public string Documento { get; set; }
    }
}