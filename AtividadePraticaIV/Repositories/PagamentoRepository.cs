using Microsoft.Data.SqlClient;
using AtividadePraticaIV.Data;
using AtividadePraticaIV.Enums;
namespace AtividadePraticaIV.Repositories;

public class PagamentoRepository
{
    public int Registrar(int assinaturaId, MetodoPagamento metodoPagamento, string mesReferencia)
    {
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var valorSql = @"SELECT P.PrecoMensal
                         FROM Assinaturas A
                         INNER JOIN Planos P ON P.Id = A.PlanoId
                         WHERE A.Id = @AssinaturaId AND A.Ativa = 1";
        using var comandoValor = new SqlCommand(valorSql, conexao);
        comandoValor.Parameters.AddWithValue("@AssinaturaId", assinaturaId);
        var resultadoValor = comandoValor.ExecuteScalar();
        if (resultadoValor == null)
        {
            throw new Exception("Assinatura não encontrada ou inativa.");
        }
        var valor = (decimal)resultadoValor;
        var sql = @"INSERT INTO Pagamentos (AssinaturaId, MetodoPagamento, Valor, DataPagamento, MesReferencia, Status)
                    OUTPUT INSERTED.Id
                    VALUES (@AssinaturaId, @MetodoPagamento, @Valor, GETDATE(), @MesReferencia, 'Pago')";
        using var comando = new SqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@AssinaturaId", assinaturaId);
        comando.Parameters.AddWithValue("@MetodoPagamento", metodoPagamento.ToString());
        comando.Parameters.AddWithValue("@Valor", valor);
        comando.Parameters.AddWithValue("@MesReferencia", mesReferencia);
        return (int)comando.ExecuteScalar()!;
    }
    public List<string> Listar()
    {
        var pagamentos = new List<string>();
        using var conexao = Conexao.ObterConexao();
        conexao.Open();
        var sql = @"SELECT PG.Id, U.Nome, P.Nome, PG.MetodoPagamento, PG.Valor, PG.DataPagamento, PG.MesReferencia, PG.Status
                    FROM Pagamentos PG
                    INNER JOIN Assinaturas A ON A.Id = PG.AssinaturaId
                    INNER JOIN Usuarios U ON U.Id = A.UsuarioId
                    INNER JOIN Planos P ON P.Id = A.PlanoId
                    ORDER BY PG.Id DESC";
        using var comando = new SqlCommand(sql, conexao);
        using var leitor = comando.ExecuteReader();
        while (leitor.Read())
        {
            pagamentos.Add($"ID {leitor.GetInt32(0)} | Usuário: {leitor.GetString(1)} | Plano: {leitor.GetString(2)} | Método: {leitor.GetString(3)} | Valor: R$ {leitor.GetDecimal(4):F2} | Data: {leitor.GetDateTime(5):dd/MM/yyyy HH:mm} | Mês: {leitor.GetString(6)} | Status: {leitor.GetString(7)}");
        }
        return pagamentos;
    }
}