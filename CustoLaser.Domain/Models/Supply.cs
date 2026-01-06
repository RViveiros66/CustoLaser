using CustoLaser.Domain.Common;
using CustoLaser.Domain.Enums;
using CustoLaser.Domain.Models;

public class Supply : Entity
{
    public string Nome { get; private set; } = string.Empty;
    public TipoInsumo Tipo { get; private set; }
    public UnidadeMedida Unidade { get; private set; }

    public decimal CustoUnitario { get; private set; } // Renomeado

    public decimal? EstoqueReferencia { get; private set; }
    public string? Observacao { get; private set; }

    public ICollection<ProductSupply> ProdutoInsumos { get; private set; } = new List<ProductSupply>();

    private Supply() { }

    public static Supply Criar(
        string nome,
        TipoInsumo tipo,
        UnidadeMedida unidade,
        decimal custoUnitario,
        decimal? estoqueReferencia = null,
        string? observacao = null)
    {
        var insumo = new Supply();
        insumo.DefinirNome(nome);
        insumo.Tipo = tipo;
        insumo.Unidade = unidade;
        insumo.DefinirCustoUnitario(custoUnitario);
        insumo.EstoqueReferencia = estoqueReferencia;
        insumo.Observacao = observacao;

        return insumo;
    }

    public void Atualizar(string nome, TipoInsumo tipo, UnidadeMedida unidade, decimal custoUnitario, decimal? estoqueReferencia, string? observacao)
    {
        DefinirNome(nome);
        Tipo = tipo;
        Unidade = unidade;
        DefinirCustoUnitario(custoUnitario);
        EstoqueReferencia = estoqueReferencia;
        Observacao = observacao;
        MarcarComoAtualizado();
    }

    public void AtualizarCusto(decimal novoCusto)
    {
        DefinirCustoUnitario(novoCusto);
        MarcarComoAtualizado();
    }

    public void AtualizarEstoqueReferencia(decimal? novoEstoque)
    {
        if (novoEstoque.HasValue && novoEstoque.Value < 0)
            throw new ArgumentException("Estoque de referência não pode ser negativo.", nameof(novoEstoque));

        EstoqueReferencia = novoEstoque;
        MarcarComoAtualizado();
    }

    private void DefinirNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do insumo não pode ser vazio.", nameof(nome));

        if (nome.Length > 100)
            throw new ArgumentException("Nome do insumo não pode ter mais que 100 caracteres.", nameof(nome));

        Nome = nome.Trim();
    }

    private void DefinirCustoUnitario(decimal custo)
    {
        if (custo < 0)
            throw new ArgumentException("Custo unitário não pode ser negativo.", nameof(custo));

        CustoUnitario = custo;
    }
}