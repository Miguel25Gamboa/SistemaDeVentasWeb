using System;
using System.ComponentModel.DataAnnotations;

namespace SistemaVentasWebb.Models
{
    public class ROL
    {
        [Key]
        public int IdRol { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
