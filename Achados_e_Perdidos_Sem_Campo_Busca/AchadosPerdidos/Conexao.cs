using Microsoft.Data.SqlClient;

namespace AchadosPerdidos
{
    // Classe usada por todos os forms para conectar no SQL Server
    public class Conexao
    {
        // Se o seu SQL Server tiver outro nome, troque o Server abaixo
        // Exemplos: localhost\SQLEXPRESS  |  (localdb)\MSSQLLocalDB  |  .
        private static string stringConexao =
            "Server=localhost\\SQLEXPRESS;Database=AchadosPerdidos;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection Conectar()
        {
            return new SqlConnection(stringConexao);
        }
    }
}
