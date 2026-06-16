using Microsoft.Data.SqlClient;
namespace AtividadePraticaIV.Data;

public static class Conexao
{
    public static string StringConexao =>
        @"Server=(localdb)\MSSQLLocalDB;Database=AtividadePraticaIV_Db;Trusted_Connection=True;TrustServerCertificate=True;";
    public static SqlConnection ObterConexao()
    {
        return new SqlConnection(StringConexao);
    }
}