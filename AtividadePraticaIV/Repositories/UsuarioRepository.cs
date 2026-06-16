using Microsoft.Data.SqlClient;
using AtividadePraticaIV.Data;
using AtividadePraticaIV.Models;
namespace AtividadePraticaIV.Repositories;

public class UsuarioRepository
{
    public int Cadastrar(Usuario usuario)
    {
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = "INSERT INTO Usuarios (Nome, Email) OUTPUT INSERTED.Id VALUES (@Nome, @Email)";
        using var comando = new SqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@Nome", usuario.Nome);
        comando.Parameters.AddWithValue("@Email", usuario.Email);
        return (int)comando.ExecuteScalar()!;
    }
    public List<Usuario> Listar()
    {
        var usuarios = new List<Usuario>();
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = "SELECT Id, Nome, Email FROM Usuarios ORDER BY Id";
        using var comando = new SqlCommand(sql, conexao);
        using var leitor = comando.ExecuteReader();
        while (leitor.Read())
        {
            usuarios.Add(new Usuario
            {
                Id = leitor.GetInt32(0),
                Nome = leitor.GetString(1),
                Email = leitor.GetString(2)
            });
        }
        return usuarios;
    }
}