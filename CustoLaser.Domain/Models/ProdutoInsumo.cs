public class ProdutoInsumo
{
    public int Id { get; private set; }

    public int ProdutoId { get; private set; }
    public int InsumoId { get; private set; }

    public decimal Quantidade { get; private set; }

    public decimal CustoUnitarioSnapshot { get; private set; }

    // ✅ CALCULADO, SEM SET
    public decimal CustoTotalSnapshot =>
        Quantidade * CustoUnitarioSnapshot;

    public DateTime DataRegistro { get; private set; }

    // 🔽 Navegações
    public Produto? Produto { get; private set; }
    public Insumo? Insumo { get; private set; }

    protected ProdutoInsumo() { } // EF

    public ProdutoInsumo(
        int produtoId,
        int insumoId,
        decimal quantidade,
        decimal custoUnitario)
    {
        ProdutoId = produtoId;
        InsumoId = insumoId;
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



