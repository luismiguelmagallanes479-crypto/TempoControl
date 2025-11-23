using System;
using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

namespace TempoControl
{
    // Servicio para gestionar los fichajes de empleados
    public class FichajeService
    {
        private readonly IRegistroFichajeRepository registroFichajeRepository;
        public FichajeService(IRegistroFichajeRepository registroFichajeRepository)
        {
            this.registroFichajeRepository = registroFichajeRepository;
        }
        // Registra la entrada de un empleado en una fecha y hora específicas 
        public void RegistrarEntrada(int empleadoId, DateTime fechaHoraEntrada)
        {
            var registro = new RegistroFichaje
            {
                EmpleadoID = empleadoId,
                HoraEntrada = fechaHoraEntrada,
                HoraSalida = null
            };
            registroFichajeRepository.RegistrarEntrada(registro);
        }
        // Registra la salida de un empleado en una fecha y hora específicas
        public void RegistrarSalida(int empleadoId, DateTime fechaHoraSalida)
        {
            registroFichajeRepository.RegistrarSalida(empleadoId, fechaHoraSalida);
        }
        public List<RegistroFichaje> ObtenerRegistrosPorEmpleado(int empleadoId, int mes, int año)
        {
            return registroFichajeRepository.ObtenerRegistrosPorEmpleado(empleadoId, mes, año);
        }
    }
}
