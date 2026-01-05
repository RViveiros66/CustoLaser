using CustoLaser.Domain.Enums;

namespace CustoLaser.Domain.Models
{
    public class Configuracao
    {
        public int ConfiguracaoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public TipoConfiguracao Tipo { get; set; }

        public decimal? ValorDecimal { get; set; }
        public string? ValorTexto { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}
