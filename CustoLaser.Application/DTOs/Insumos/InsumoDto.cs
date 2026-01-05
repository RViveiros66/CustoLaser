using CustoLaser.Domain.Enums;

namespace CustoLaser.Application.DTOs.Insumos;

public class InsumoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public TipoInsumo Tipo { get; set; }
    public UnidadeMedida Unidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal? Estoque { get; set; }
    public string? Observacao { get; set; }
    public DateTime DataCadastro { get; set; }
    public DateTime? DataAtualizacao { get; set; }
}

