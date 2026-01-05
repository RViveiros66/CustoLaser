namespace CustoLaser.Application.DTOs.Parametros.CategoriaParametro
{
    public class UpdateCategoriaParametroDto
    {
        public int CategoriaParametroId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
    }
}


