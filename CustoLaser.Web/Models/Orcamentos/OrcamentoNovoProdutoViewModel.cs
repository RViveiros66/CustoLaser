using System.ComponentModel.DataAnnotations;

namespace CustoLaser.Web.Models.Orcamentos
{
    public class OrcamentoNovoProdutoViewModel
    {
        // Só para identificar na tela (opcional)
        public string? NomeProduto { get; set; }

        [Required(ErrorMessage = "Informe o tempo de corte (minutos).")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "O tempo de corte deve ser maior que zero.")]
        public decimal? TempoCortePadraoMinutos { get; set; }

        // Lista de insumos do rascunho
        public List<OrcamentoNovoProdutoInsumoViewModel> Itens { get; set; } = new();
    }
}


