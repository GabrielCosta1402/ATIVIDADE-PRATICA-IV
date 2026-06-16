using Microsoft.Data.SqlClient;
namespace AtividadePraticaIV.Data;

public static class DatabaseCreator
{
    private static readonly string MasterConnection =
        @"Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";
    public static void CriarBancoETabelas()
    {
        using var master = new SqlConnection(MasterConnection);
        master.Open();
        Executar(master, "IF DB_ID('AtividadePraticaIV_Db') IS NULL CREATE DATABASE AtividadePraticaIV_Db;");
        using var banco = Conexao.ObterConexao();
        banco.Open();
        string[] comandos =
        {
            @"IF OBJECT_ID('dbo.Planos', 'U') IS NULL
            CREATE TABLE Planos (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Nome VARCHAR(50) NOT NULL,
                QuantidadeTelas INT NOT NULL,
                QualidadeVideo VARCHAR(50) NOT NULL,
                AcessoConteudos VARCHAR(200) NOT NULL,
                PrecoMensal DECIMAL(10,2) NOT NULL
            );",
            @"IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
            CREATE TABLE Usuarios (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Nome VARCHAR(100) NOT NULL,
                Email VARCHAR(100) NOT NULL UNIQUE
            );",
            @"IF OBJECT_ID('dbo.Conteudos', 'U') IS NULL
            CREATE TABLE Conteudos (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Titulo VARCHAR(100) NOT NULL,
                Tipo VARCHAR(20) NOT NULL,
                ClassificacaoIndicativa VARCHAR(10) NOT NULL,
                PlanoMinimoId INT NOT NULL,
                FOREIGN KEY (PlanoMinimoId) REFERENCES Planos(Id)
            );",
            @"IF OBJECT_ID('dbo.Assinaturas', 'U') IS NULL
            CREATE TABLE Assinaturas (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                UsuarioId INT NOT NULL,
                PlanoId INT NOT NULL,
                DataInicio DATE NOT NULL,
                DiaVencimento INT NOT NULL,
                Ativa BIT NOT NULL,
                FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
                FOREIGN KEY (PlanoId) REFERENCES Planos(Id)
            );",
            @"IF OBJECT_ID('dbo.Pagamentos', 'U') IS NULL
            CREATE TABLE Pagamentos (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                AssinaturaId INT NOT NULL,
                MetodoPagamento VARCHAR(20) NOT NULL,
                Valor DECIMAL(10,2) NOT NULL,
                DataPagamento DATETIME NOT NULL,
                MesReferencia VARCHAR(7) NOT NULL,
                Status VARCHAR(20) NOT NULL,
                FOREIGN KEY (AssinaturaId) REFERENCES Assinaturas(Id)
            );",
            @"IF NOT EXISTS (SELECT 1 FROM Planos)
            INSERT INTO Planos (Nome, QuantidadeTelas, QualidadeVideo, AcessoConteudos, PrecoMensal)
            VALUES
            ('Básico', 1, 'HD', 'Filmes e séries do catálogo básico', 29.90),
            ('Premium', 4, '4K', 'Todos os filmes e séries da plataforma', 49.90);",
            @"IF NOT EXISTS (SELECT 1 FROM Conteudos)
            INSERT INTO Conteudos (Titulo, Tipo, ClassificacaoIndicativa, PlanoMinimoId)
            VALUES
            ('A Origem', 'Filme', '14', 1),
            ('Série Mistério Total', 'Serie', '16', 1),
            ('Documentário Premium', 'Filme', 'Livre', 2);"
        };
        foreach (var comando in comandos)
        {
            Executar(banco, comando);
        }
    }
    private static void Executar(SqlConnection conexao, string sql)
    {
        using var comando = new SqlCommand(sql, conexao);
        comando.ExecuteNonQuery();
    }
}