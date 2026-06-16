namespace AtividadePraticaIV.Models;

public class Assinatura
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int PlanoId { get; set; }
    public DateTime DataInicio { get; set; }
    public int DiaVencimento { get; set; }
    public bool Ativa { get; set; }
}