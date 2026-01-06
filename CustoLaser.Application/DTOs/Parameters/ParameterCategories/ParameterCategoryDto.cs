namespace CustoLaser.Application.DTOs.Parameters.ParameterCategories;

public class ParameterCategoryDto
{
    public int Id => CategoriaParametroId;
    public int CategoriaParametroId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Ativo { get; set; }
}


