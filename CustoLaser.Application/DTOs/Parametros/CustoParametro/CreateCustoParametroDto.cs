namespace CustoLaser.Application.DTOs.Parametros.CustoParametro
{
    public class CreateCustoParametroDto
    {
        public int CategoriaParametroId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string? Observacao { get; set; }
    }
}

