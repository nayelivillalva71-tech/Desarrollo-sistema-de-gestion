using System.Data.SqlClient;

namespace Desarrollo_de_un_Sistema_de_Gestión
{
    public class Conexion
    {
        public SqlConnection cn = new SqlConnection(
            @"Data Source=LAPTOP-DLBEB39F;
              Initial Catalog=BibliotecaDB;
              Integrated Security=True");
    }
}