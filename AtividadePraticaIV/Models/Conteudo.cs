using AtividadePraticaIV.Enums;
namespace AtividadePraticaIV.Models;

public class Conteudo
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public TipoConteudo Tipo { get; set; }
    public string ClassificacaoIndicativa { get; set; } = string.Empty;
    public int PlanoMinimoId { get; set; }
    public string ObterResumo()
    {
        return $"ID {Id} | {Titulo} | {Tipo} | Classificação: {ClassificacaoIndicativa} | Plano mínimo ID: {PlanoMinimoId}";
    }
}