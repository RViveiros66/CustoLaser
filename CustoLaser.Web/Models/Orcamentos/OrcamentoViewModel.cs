using System.ComponentModel.DataAnnotations;

namespace CustoLaser.Web.Models.Orcamentos
{
    public class OrcamentoViewModel : IValidatableObject
    {
        public OrcamentoModo Modo { get; set; } = OrcamentoModo.Existente;

        // Produto existente
        public int? ProdutoId { get; set; }
        public string? Busca { get; set; }

        // Dropdown de produtos
        public List<OrcamentoProdutoOpcaoViewModel> Produtos { get; set; } = new();

        // ✅ NOVO: dropdown para Produto Novo
        public List<InsumoOpcaoViewModel> InsumosDisponiveis { get; set; } = new();

        // Produto novo (rascunho)
        public OrcamentoNovoProdutoViewModel NovoProduto { get; set; } = new();

        // 3 quantidades e 3 margens (sem valores padrão)
        public List<decimal?> Quantidades { get; set; } = new() { null, null, null };
        public List<decimal?> Margens { get; set; } = new() { null, null, null };

        // Mensagens amigáveis (se você estiver usando na View)
        public List<string> Erros { get; set; } = new();

        // Resultado
        public List<OrcamentoResultadoViewModel> Resultados { get; set; } = new();

        public ProdutoInfoViewModel? ProdutoInfo { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // valida quantidades/margens: se preenchido, precisa ser > 0
            for (int i = 0; i < Quantidades.Count; i++)
            {
                if (Quantidades[i].HasValue && Quantidades[i]!.Value <= 0)
                    yield return new ValidationResult($"Quantidade {i + 1} deve ser maior que zero.", new[] { nameof(Quantidades) });
            }

            for (int i = 0; i < Margens.Count; i++)
            {
                if (Margens[i].HasValue && Margens[i]!.Value <= 0)
                    yield return new ValidationResult($"Margem {i + 1} deve ser maior que zero.", new[] { nameof(Margens) });
            }

            // modo existente precisa de produto selecionado (na hora de calcular)
            if (Modo == OrcamentoModo.Existente && ProdutoId.HasValue && ProdutoId.Value <= 0)
                yield return new ValidationResult("Selecione um produto válido.", new[] { nameof(ProdutoId) });
        }
    }
}




