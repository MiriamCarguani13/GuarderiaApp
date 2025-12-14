using System;
using System.Data;
using MySqlConnector;  // ¡Importante! Esto viene con MySqlConnector

namespace GuarderiaApp
{
    public static class ConexionBD
    {
        // Cambia aquí tus datos de MySQL
        private static string cadena = "Server=localhost;" +
                                       "Database=guarderia;" +
                                       "Uid=root;" +              // Tu usuario de MySQL
                                       "Pwd=12salchipapa;" +      // Tu contraseña (déjala vacía si no tienes, o ponla)
                                       "Port=3306;";              // Descomenta si usas puerto diferente

        // Método genérico para ejecutar stored procedures que NO devuelven datos (INSERT, UPDATE, DELETE, o los que generan facturas)
        public static void EjecutarProcedure(string nombreProcedure, MySqlParameter[] parametros = null)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    using (MySqlCommand cmd = new MySqlCommand(nombreProcedure, conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parametros != null)
                            cmd.Parameters.AddRange(parametros);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al ejecutar el procedure: " + ex.Message);
                }
            }
        }

        // Método para ejecutar stored procedures que SÍ devuelven datos (SELECT, consultas, reportes)
        public static DataTable ObtenerDatos(string nombreProcedure, MySqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conexion = new MySqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    using (MySqlCommand cmd = new MySqlCommand(nombreProcedure, conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parametros != null)
                            cmd.Parameters.AddRange(parametros);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener datos: " + ex.Message);
                }
            }
            return dt;
        }

        // Nuevos métodos para ejecutar consultas SQL en texto (CommandType.Text)
        public static void EjecutarSQL(string sql, MySqlParameter[] parametros = null)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (parametros != null)
                            cmd.Parameters.AddRange(parametros);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al ejecutar la consulta SQL: " + ex.Message);
                }
            }
        }

        public static DataTable ObtenerDatosSQL(string sql, MySqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conexion = new MySqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (parametros != null)
                            cmd.Parameters.AddRange(parametros);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener datos SQL: " + ex.Message);
                }
            }
            return dt;
        }

        // Método para probar la conexión (útil al inicio)
        public static bool ProbarConexion()
        {
            using (MySqlConnection conexion = new MySqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}