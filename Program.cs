using System;
// using System.Collections.Generic;

namespace TempoControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Repositorios (aquí se usan las implementaciones que tengas)
            IEmpleadoRepository empleadoRepo = new EmpleadoRepository();
            IRegistroFichajeRepository fichajeRepo = new RegistroFichajeRepository();

            // Servicios (lógica de negocio)
            EmpleadoService empleadoService = new EmpleadoService(empleadoRepo);
            FichajeService fichajeService = new FichajeService(fichajeRepo);
            ReporteService reporteService = new ReporteService(empleadoRepo, fichajeRepo);

            int opcion = -1;

            while (opcion != 0)
            {
                Console.Clear();
                Console.WriteLine("-- TEMPO CONTROL --");
                Console.WriteLine("1. Crear empleado");           
                Console.WriteLine("2. Listar empleados");         
                Console.WriteLine("3. Actualizar empleado");     
                Console.WriteLine("4. Desactivar empleado");     
                Console.WriteLine("5. Registrar Entrada");      
                Console.WriteLine("6. Registrar Salida");        
                Console.WriteLine("7. Generar Reporte Mensual"); 
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1:
                        // Crear 
                        Console.Clear();
                        Console.WriteLine("--- CREAR EMPLEADO ---");
                        Console.Write("Nombre y Apellido completo: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Departamento: ");
                        string departamento = Console.ReadLine();
                        Console.Write("Posición: ");
                        string posicion = Console.ReadLine();

                        empleadoService.CrearEmpleado(nombre, "", departamento, posicion);
                        Console.WriteLine("Empleado creado. Presione Enter para Continuar ...");
                        Console.ReadLine();
                        break;

                    case 2:
                        // Listar los empleados
                        Console.Clear();
                        Console.WriteLine("--- LISTA DE EMPLEADOS ---");
                        var todos = empleadoService.ObtenerTodosLosEmpleados();
                        if (todos == null || todos.Count == 0)
                        {
                            Console.WriteLine("No hay empleados por el momento.");
                        }
                        else
                        {
                            foreach (var e in todos)
                            {
                                Console.WriteLine($"{e.ID} | {e.Nombre} {e.Apellido} | {e.Departamento} | {e.Posicion} | {(e.Activo ? "Activo" : "Inactivo")}");
                            }
                        }
                        Console.WriteLine(" Presiona Enter...");
                        Console.ReadLine();
                        break;

                    case 3:
                        // Actualizar empleado
                        Console.Clear();
                        Console.WriteLine("--- ACTUALIZAR EMPLEADO ---");
                        Console.Write("ID: ");
                        int.TryParse(Console.ReadLine(), out int idAct);
                        var empAct = empleadoService.ObtenerEmpleadoPorId(idAct);
                        if (empAct == null)
                        {
                            Console.WriteLine("Empleado no se ah encontrado.  Dale Enter para Continuar...");
                            Console.ReadLine();
                            break;
                        }

                        // empAct encontrado = Para pedir nuevos datos
                        Console.Write($"Nuevo nombre (actual: {empAct.Nombre}): ");
                        string nn = Console.ReadLine();
                        Console.Write($"Nuevo apellido (actual: {empAct.Apellido}): ");
                        string na = Console.ReadLine();
                        Console.Write($"Nuevo depto (actual: {empAct.Departamento}): ");
                        string nd = Console.ReadLine();
                        Console.Write($"Nueva posición (actual: {empAct.Posicion}): ");
                        string np = Console.ReadLine();

                        // 'IsNullOrWhiteSpace' para mantener el valor actual si no se ingresa nada
                        empleadoService.ActualizarEmpleado(empAct.ID,
                            string.IsNullOrWhiteSpace(nn) ? empAct.Nombre : nn,
                            string.IsNullOrWhiteSpace(na) ? empAct.Apellido : na,
                            string.IsNullOrWhiteSpace(nd) ? empAct.Departamento : nd,
                            string.IsNullOrWhiteSpace(np) ? empAct.Posicion : np);

                        Console.WriteLine("Actualizado. Presione Enter para continuar ...");
                        Console.ReadLine();
                        break;

                    case 4:
                        // Desactivar
                        Console.Clear();
                        Console.WriteLine("--- DESACTIVAR EMPLEADO ---");
                        Console.Write("ID: ");
                        int.TryParse(Console.ReadLine(), out int idDes);
                        empleadoService.DesactivarEmpleado(idDes);
                        Console.WriteLine("Si existía, quedó desactivado. presiona Enter para continuar ...");
                        Console.ReadLine();
                        break;

                    case 5:
                        // Registrar Entrada
                        Console.Clear();
                        Console.WriteLine("--- REGISTRAR ENTRADA ---");
                        Console.Write("ID  del empleado: ");
                        int.TryParse(Console.ReadLine(), out int idEnt);
                        fichajeService.RegistrarEntrada(idEnt, DateTime.Now);
                        Console.WriteLine("Entrada registrada correctamente. Presione Enter...");
                        Console.ReadLine();
                        break;

                    case 6:
                        // Registrar Salida
                        Console.Clear();
                        Console.WriteLine("--- REGISTRAR SALIDA ---");
                        Console.Write("ID empleado: ");
                        int.TryParse(Console.ReadLine(), out int idSal);
                        fichajeService.RegistrarSalida(idSal, DateTime.Now);
                        Console.WriteLine("Salida registrada. por favor precione Enter para continuar...");
                        Console.ReadLine();
                        break;

                    case 7:
                        // Generar reporte mensual (RF-03)
                        Console.Clear();
                        Console.WriteLine("--- REPORTE MENSUAL ---");
                        Console.Write("Mes (1-30): ");
                        int.TryParse(Console.ReadLine(), out int mes);
                        Console.Write("Año: ");
                        int.TryParse(Console.ReadLine(), out int año);

                        reporteService.GenerarReporteMensual(mes, año);
                        Console.WriteLine("Presiona Enter continuar...");
                        Console.ReadLine();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo Buena suerte ...");
                        break;

                    default:
                        Console.WriteLine("Uhh! has cometido un Error. Presiona para Enter...");
                        Console.ReadLine();
                        break;

                    // Fin. fue todo reto pero se logro por fin.
                }
            }
        }
    }
}

