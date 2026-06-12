using System.Data.SqlClient;

namespace Estacionamento.Data
{
    public class Conexao
    {
        private static string connectionString = @"Server=localhost\SQLEXPRESS;Database=EstacionamentoDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Flag para simular em memoria caso nao conecte ao SQL Server
        public static bool UsarSimulacao = false;

        public static SqlConnection ObterConexao()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            return conn;
        }
    }
}
