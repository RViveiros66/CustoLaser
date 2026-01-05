namespace CustoLaser.Application.DTOs.Parametros.ParametroSistema
{
    public class CreateParametroSistemaDto
    {
        public int CategoriaParametroId { get; set; }
        public string Chave { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;

        public string TipoValor { get; set; } = string.Empty;

        public decimal? ValorDecimal { get; set; }
        public int? ValorInteiro { get; set; }
        public string? ValorTexto { get; set; }
        public bool? ValorBooleano { get; set; }
    }
}


