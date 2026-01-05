using CustoLaser.Domain.Common;
using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Entities
{
    public class OrcamentoItem : Entity
    {
        public int OrcamentoId { get; private set; }
        public Orcamento Orcamento { get; private set; } = null!;

        public int ProdutoId { get; private set; }
        public Produto Produto { get; private set; } = null!;

        public decimal Quantidade { get; private set; }
        public decimal CustoUnitario { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public decimal LucroUnitario { get; private set; }
        public decimal MargemPercentual { get; private set; }

        public OrcamentoItem(
            int produtoId,
            decimal quantidade,
            decimal custoUnitario,
            decimal margemPercentual
        )
        {
            ProdutoId = produtoId;
            Quantidade = quantidade;
            CustoUnitario = custoUnitario;
            MargemPercentual = margemPercentual;
        }


        public OrcamentoItem(
            int orcamentoId,
            int produtoId,
            decimal quantidade,
            decimal custoUnitario,
            decimal precoUnitario,
            decimal lucroUnitario)
        {
            OrcamentoId = orcamentoId;
            ProdutoId = produtoId;
            Quantidade = quantidade;
            CustoUnitario = custoUnitario;
            PrecoUnitario = precoUnitario;
            LucroUnitario = lucroUnitario;
        }
    }
}


