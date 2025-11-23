using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

namespace TempoControl
{
    // aqui es donde se definen los registros de fichaje
    public class RegistroFichaje
    {

        public int ID { get; set; }
        public int EmpleadoID { get; set; }

        public DateTime? HoraEntrada { get; set; } 
        public DateTime? HoraSalida { get; set; }
    }

}
