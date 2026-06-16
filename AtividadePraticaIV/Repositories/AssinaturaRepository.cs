using Microsoft.Data.SqlClient;
using AtividadePraticaIV.Data;
namespace AtividadePraticaIV.Repositories;

public class AssinaturaRepository
{
    public int Criar(int usuarioId, int planoId, int diaVencimento)
    {
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = @"INSERT INTO Assinaturas (UsuarioId, PlanoId, DataInicio, DiaVencimento, Ativa)
                    OUTPUT INSERTED.Id
                    VALUES (@UsuarioId, @PlanoId, GETDATE(), @DiaVencimento, 1)";
        using var comando = new SqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@UsuarioId", usuarioId);
        comando.Parameters.AddWithValue("@PlanoId", planoId);
        comando.Parameters.AddWithValue("@DiaVencimento", diaVencimento);
        return (int)comando.ExecuteScalar()!;
    }
    public List<string> Listar()
    {
        var assinaturas = new List<string>();
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = @"SELECT A.Id, U.Nome, P.Nome, A.DataInicio, A.DiaVencimento, A.Ativa
                    FROM Assinaturas A
                    INNER JOIN Usuarios U ON U.Id = A.UsuarioId
                    INNER JOIN Planos P ON P.Id = A.PlanoId
                    ORDER BY A.Id DESC";
        using var comando = new SqlCommand(sql, conexao);
        using var leitor = comando.ExecuteReader();
        while (leitor.Read())
        {
            var status = leitor.GetBoolean(5) ? "Ativa" : "Inativa";
            assinaturas.Add($"ID {leitor.GetInt32(0)} | Usuário: {leitor.GetString(1)} | Plano: {leitor.GetString(2)} | Início: {leitor.GetDateTime(3):dd/MM/yyyy} | Vencimento: dia {leitor.GetInt32(4)} | {status}");
        }
        return assinaturas;
    }
}