using Microsoft.Data.SqlClient;
using AtividadePraticaIV.Data;
using AtividadePraticaIV.Enums;
using AtividadePraticaIV.Models;
namespace AtividadePraticaIV.Repositories;

public class ConteudoRepository
{
    public int Cadastrar(Conteudo conteudo)
    {
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = @"INSERT INTO Conteudos (Titulo, Tipo, ClassificacaoIndicativa, PlanoMinimoId)
                    OUTPUT INSERTED.Id
                    VALUES (@Titulo, @Tipo, @ClassificacaoIndicativa, @PlanoMinimoId)";
        using var comando = new SqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@Titulo", conteudo.Titulo);
        comando.Parameters.AddWithValue("@Tipo", conteudo.Tipo.ToString());
        comando.Parameters.AddWithValue("@ClassificacaoIndicativa", conteudo.ClassificacaoIndicativa);
        comando.Parameters.AddWithValue("@PlanoMinimoId", conteudo.PlanoMinimoId);
        return (int)comando.ExecuteScalar()!;
    }
    public List<Conteudo> Listar()
    {
        var conteudos = new List<Conteudo>();
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = "SELECT Id, Titulo, Tipo, ClassificacaoIndicativa, PlanoMinimoId FROM Conteudos ORDER BY Id";
        using var comando = new SqlCommand(sql, conexao);
        using var leitor = comando.ExecuteReader();
        while (leitor.Read())
        {
            conteudos.Add(new Conteudo
            {
                Id = leitor.GetInt32(0),
                Titulo = leitor.GetString(1),
                Tipo = Enum.Parse<TipoConteudo>(leitor.GetString(2)),
                ClassificacaoIndicativa = leitor.GetString(3),
                PlanoMinimoId = leitor.GetInt32(4)
            });
        }
        return conteudos;
    }
}