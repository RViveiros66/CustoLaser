public class ProductSupply
{
    public int Id { get; private set; }

    public int ProductId { get; private set; }
    public int SupplyId { get; private set; }

    public decimal Quantidade { get; private set; }

    public decimal CustoUnitarioSnapshot { get; private set; }

    // ✅ CALCULADO, SEM SET
    public decimal CustoTotalSnapshot =>
        Quantidade * CustoUnitarioSnapshot;

    public DateTime DataRegistro { get; private set; }

    // 🔽 Navegações
    public Product? Produto { get; private set; }
    public Supply? Insumo { get; private set; }

    protected ProductSupply() { } // EF

    public ProductSupply(
        int produtoId,
        int insumoId,
        decimal quantidade,
        decimal custoUnitario)
    {
        ProductId = produtoId;
        SupplyId = insumoId;
        Quantidade = quantidade;
        DataRegistro = DateTime.UtcNow;

        AtualizarCustoSnapshot(custoUnitario);
    }

    public void AtualizarCustoSnapshot(decimal novoCustoUnitario)
    {
        CustoUnitarioSnapshot = novoCustoUnitario;
        // ❌ NÃO seta custo total
    }

    public void AtualizarQuantidade(decimal novaQuantidade)
    {
        Quantidade = novaQuantidade;
        // ❌ NÃO seta custo total
    }
}



