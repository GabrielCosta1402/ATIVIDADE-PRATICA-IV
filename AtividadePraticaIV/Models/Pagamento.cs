using AtividadePraticaIV.Enums;
namespace AtividadePraticaIV.Models;

public class Pagamento
{
    public int Id { get; set; }
    public int AssinaturaId { get; set; }
    public MetodoPagamento MetodoPagamento { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataPagamento { get; set; }
    public string MesReferencia { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}