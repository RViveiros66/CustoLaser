namespace CustoLaser.Application.DTOs.Parameters.ParameterCategories;

public class UpdateParameterCategoryDto
{
    public int CategoriaParametroId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
}


