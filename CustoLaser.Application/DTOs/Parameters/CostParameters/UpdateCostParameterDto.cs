namespace CustoLaser.Application.DTOs.Parameters.CostParameters;

public class UpdateCostParameterDto
{
    public int CustoParametroId { get; set; }
    public int CategoriaParametroId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string? Observacao { get; set; }
}

