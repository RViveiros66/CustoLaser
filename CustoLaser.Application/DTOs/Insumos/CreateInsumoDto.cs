using CustoLaser.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CustoLaser.Application.DTOs.Insumos;

public class CreateInsumoDto
{
    public string Nome { get; set; } = string.Empty;
    [Required]
    public TipoInsumo Tipo { get; set; }
    [Required]
    public UnidadeMedida Unidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal? Estoque { get; set; }
    public string? Observacao { get; set; }
}