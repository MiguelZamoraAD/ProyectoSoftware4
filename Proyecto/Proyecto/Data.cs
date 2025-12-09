using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class ConexionBD
    {
        public static MySqlConnection ObtenerConexion()
        {
            string cadena = "Server=localhost;DataBase=LibroPTY;Uid=root;Pwd=miguel2003Zamora;";
            MySqlConnection conexion = new MySqlConnection(cadena);
            return conexion;
        }
    }
}