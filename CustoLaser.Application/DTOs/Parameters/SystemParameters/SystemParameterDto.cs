namespace CustoLaser.Application.DTOs.Parameters.SystemParameters;

public class SystemParameterDto
{
    public int ParametroSistemaId { get; set; }
    public int CategoriaParametroId { get; set; }

    public string Chave { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;

    public string TipoValor { get; set; } = string.Empty;

    public decimal? ValorDecimal { get; set; }
    public int? ValorInteiro { get; set; }
    public string? ValorTexto { get; set; }
    public bool? ValorBooleano { get; set; }

    public bool Ativo { get; set; }
    public DateTime DataAtualizacao { get; set; }
}

