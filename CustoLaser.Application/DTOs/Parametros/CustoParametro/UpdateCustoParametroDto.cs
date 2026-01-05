namespace CustoLaser.Application.DTOs.Parametros.CustoParametro
{
    public class UpdateCustoParametroDto
    {
        public int CustoParametroId { get; set; }
        public int CategoriaParametroId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string? Observacao { get; set; }
    }
}

