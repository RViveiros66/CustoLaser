using CustoLaser.Domain.Common;
using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Entities
{
    public class QuoteItem : Entity
    {
        public int QuoteId { get; private set; }
        public Quote Quote { get; private set; } = null!;

        public int ProdutoId { get; private set; }
        public Produto Produto { get; private set; } = null!;

        public decimal Quantidade { get; private set; }
        public decimal CustoUnitario { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public decimal LucroUnitario { get; private set; }
        public decimal MargemPercentual { get; private set; }

        public QuoteItem(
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


        public QuoteItem(
            int quoteId,
            int produtoId,
            decimal quantidade,
            decimal custoUnitario,
            decimal precoUnitario,
            decimal lucroUnitario)
        {
            QuoteId = quoteId;
            ProdutoId = produtoId;
            Quantidade = quantidade;
            CustoUnitario = custoUnitario;
            PrecoUnitario = precoUnitario;
            LucroUnitario = lucroUnitario;
        }
    }
}


