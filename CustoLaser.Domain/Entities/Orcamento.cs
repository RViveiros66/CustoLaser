using System;
using System.Collections.Generic;

namespace CustoLaser.Domain.Entities
{
    public class Orcamento
    {
        public int Id { get; private set; }

        // Produto
        public int? ProdutoId { get; private set; }
        public string ProdutoNome { get; private set; } = string.Empty;

        // Dados do orçamento
        public decimal Quantidade { get; private set; }
        public decimal MargemPercentual { get; private set; }

        // Valores unitários
        public decimal CustoUnitario { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public decimal LucroUnitario { get; private set; }

        // Totais
        public decimal CustoTotal { get; private set; }
        public decimal PrecoTotal { get; private set; }
        public decimal LucroTotal { get; private set; }

        // Auditoria
        public DateTime DataCriacao { get; private set; }
        public DateTime DataCadastro { get; private set; }

        public ICollection<OrcamentoItem> Itens { get; private set; } = new List<OrcamentoItem>();

        // EF
        protected Orcamento()
        {
            DataCadastro = DateTime.Now;
        }

        private Orcamento(
            int? produtoId,
            string produtoNome,
            decimal quantidade,
            decimal margemPercentual,
            decimal custoUnitario,
            decimal precoUnitario,
            decimal lucroUnitario)
        {
            ProdutoId = produtoId;
            ProdutoNome = produtoNome;

            Quantidade = quantidade;
            MargemPercentual = margemPercentual;

            CustoUnitario = custoUnitario;
            PrecoUnitario = precoUnitario;
            LucroUnitario = lucroUnitario;

            CustoTotal = custoUnitario * quantidade;
            PrecoTotal = precoUnitario * quantidade;
            LucroTotal = lucroUnitario * quantidade;

            DataCriacao = DateTime.UtcNow;
        }

        public static Orcamento Criar(
            int? produtoId,
            string produtoNome,
            decimal quantidade,
            decimal margemPercentual,
            decimal custoUnitario,
            decimal precoUnitario,
            decimal lucroUnitario)
        {
            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero.");

            if (margemPercentual < 0)
                throw new ArgumentException("Margem não pode ser negativa.");

            return new Orcamento(
                produtoId,
                produtoNome,
                quantidade,
                margemPercentual,
                custoUnitario,
                precoUnitario,
                lucroUnitario);
        }
    }
}
