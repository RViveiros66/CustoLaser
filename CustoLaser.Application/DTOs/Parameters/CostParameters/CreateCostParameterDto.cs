namespace CustoLaser.Application.DTOs.Parameters.CostParameters;

public class CreateCostParameterDto
{
    public int CategoriaParametroId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string? Observacao { get; set; }
}

