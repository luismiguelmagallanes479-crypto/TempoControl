using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempoControl
{
    // Clase que representa un empleado en el sistema de control de tiempo
    public class Empleado
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Departamento { get; set; }
        public string Posicion { get; set; }
        // Marca para no eliminar datos históricos
        public bool Activo { get; set; } = true;
    }
}
