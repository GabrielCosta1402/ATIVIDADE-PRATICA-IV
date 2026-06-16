namespace AtividadePraticaIV.Models;

public class PlanoAssinatura
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeTelas { get; set; }
    public string QualidadeVideo { get; set; } = string.Empty;
    public string AcessoConteudos { get; set; } = string.Empty;
    public decimal PrecoMensal { get; set; }
    public string ObterResumo()
    {
        return $"ID {Id} | {Nome} | {QuantidadeTelas} tela(s) | {QualidadeVideo} | R$ {PrecoMensal:F2}";
    }
}