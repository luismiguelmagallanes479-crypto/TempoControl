// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
using System.Data.SqlClient;


namespace TempoControl
{
    public static class SQLConnectionFactory
    {
        private const string NombreBD = "TempoControlDB";

        public static SqlConnection CrearConexion(string database = "")
        {
            string connectionString;

            if (string.IsNullOrEmpty(database))
            {
                connectionString = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;";
            }
            else
            {
                connectionString = $@"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database={database};";
            }

            return new SqlConnection(connectionString);
        }

        public static void InicializarBaseDatos()
        {
            // 1) Crear base de datos si no existe
            using (var conexion = CrearConexion())
            {
                conexion.Open();

                string crearBD = $@"
                    IF DB_ID('{NombreBD}') IS NULL 
                    CREATE DATABASE {NombreBD};";

                using (var cmd = new SqlCommand(crearBD, conexion))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            // 2) Crear tablas para empleados y registros de fichaje
            using (var conexion = CrearConexion(NombreBD))
            {
                conexion.Open();

                string tablaEmpleados = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Empleados')
                    CREATE TABLE Empleados (
                        ID INT IDENTITY(1,1) PRIMARY KEY,
                        Nombre NVARCHAR(50) NOT NULL,
                        Apellido NVARCHAR(50) NOT NULL,
                        Departamento NVARCHAR(50) NOT NULL,
                        Posicion NVARCHAR(50) NOT NULL,
                        Activo BIT NOT NULL
                    );";

                string tablaFichaje = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RegistroFichaje')
                    CREATE TABLE RegistroFichaje (
                        ID INT IDENTITY(1,1) PRIMARY KEY,
                        EmpleadoID INT NOT NULL,
                        FechaHoraEntrada DATETIME NOT NULL,
                        FechaHoraSalida DATETIME NULL,
                        FOREIGN KEY (EmpleadoID) REFERENCES Empleados(ID)
                    );";

                using (var cmd = new SqlCommand(tablaEmpleados, conexion))
                    cmd.ExecuteNonQuery();

                using (var cmd = new SqlCommand(tablaFichaje, conexion))
                    cmd.ExecuteNonQuery();
            }
        }
    }
}


