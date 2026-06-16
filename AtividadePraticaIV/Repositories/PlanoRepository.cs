using Microsoft.Data.SqlClient;
using AtividadePraticaIV.Data;
using AtividadePraticaIV.Models;
namespace AtividadePraticaIV.Repositories;

public class PlanoRepository
{
    public List<PlanoAssinatura> Listar()
    {
        var planos = new List<PlanoAssinatura>();
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = "SELECT Id, Nome, QuantidadeTelas, QualidadeVideo, AcessoConteudos, PrecoMensal FROM Planos ORDER BY Id";
        using var comando = new SqlCommand(sql, conexao);
        using var leitor = comando.ExecuteReader();
        while (leitor.Read())
        {
            planos.Add(new PlanoAssinatura
            {
                Id = leitor.GetInt32(0),
                Nome = leitor.GetString(1),
                QuantidadeTelas = leitor.GetInt32(2),
                QualidadeVideo = leitor.GetString(3),
                AcessoConteudos = leitor.GetString(4),
                PrecoMensal = leitor.GetDecimal(5)
            });
        }
        return planos;
    }
    public PlanoAssinatura? BuscarPorId(int id)
    {
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = "SELECT Id, Nome, QuantidadeTelas, QualidadeVideo, AcessoConteudos, PrecoMensal FROM Planos WHERE Id = @Id";
        using var comando = new SqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@Id", id);
        using var leitor = comando.ExecuteReader();
        if (!leitor.Read())
        {
            return null;
        }
        return new PlanoAssinatura
        {
            Id = leitor.GetInt32(0),
            Nome = leitor.GetString(1),
            QuantidadeTelas = leitor.GetInt32(2),
            QualidadeVideo = leitor.GetString(3),
            AcessoConteudos = leitor.GetString(4),
            PrecoMensal = leitor.GetDecimal(5)
        };
    }
}