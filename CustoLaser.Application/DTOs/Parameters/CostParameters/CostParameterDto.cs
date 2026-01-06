namespace CustoLaser.Application.DTOs.Parameters.CostParameters;

public class CostParameterDto
{
    public int CustoParametroId { get; set; }
    public int CategoriaParametroId { get; set; }

    public string NomeCategoria { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string? Observacao { get; set; }
    public DateTime DataCadastro { get; set; }
}

