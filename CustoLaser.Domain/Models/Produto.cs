using CustoLaser.Domain.Common;
using CustoLaser.Domain.Models;

public class Produto : Entity
{
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public int AlturaMm { get; private set; }
    public int LarguraMm { get; private set; }
    public decimal TempoCortePadraoMinutos { get; private set; }
    public decimal? UltimoPrecoVenda { get; private set; }
    public int MaquinaId { get; private set; }
    public Maquina Maquina { get; private set; } = null!;

    private readonly List<ProdutoInsumo> _insumos = new();
    public IReadOnlyCollection<ProdutoInsumo> Insumos => _insumos.AsReadOnly();

    private Produto() { }

    public static Produto Criar(
        string nome,
        int alturaMm,
        int larguraMm,
        decimal tempoCortePadraoMinutos,
        int maquinaId,
        string? descricao = null)
    {
        var produto = new Produto();
        produto.DefinirNome(nome);
        produto.DefinirDimensoes(alturaMm, larguraMm);
        produto.DefinirTempoCortePadrao(tempoCortePadraoMinutos);
        produto.MaquinaId = maquinaId;
        produto.Descricao = descricao;

        return produto;
    }


    public void Atualizar(
        string nome,
        int alturaMm,
        int larguraMm,
        decimal tempoCortePadraoMinutos,
        string? descricao)
    {
        DefinirNome(nome);
        DefinirDimensoes(alturaMm, larguraMm);
        DefinirTempoCortePadrao(tempoCortePadraoMinutos);
        Descricao = descricao;
        MarcarComoAtualizado();
    }

    public void AtualizarUltimoPrecoVenda(decimal preco)
    {
        if (preco < 0)
            throw new ArgumentException("Preço não pode ser negativo.", nameof(preco));

        UltimoPrecoVenda = preco;
        MarcarComoAtualizado();
    }

    public void AdicionarInsumo(ProdutoInsumo produtoInsumo)
    {
        if (_insumos.Any(i => i.InsumoId == produtoInsumo.InsumoId))
            throw new InvalidOperationException("Este insumo já está associado ao produto.");

        _insumos.Add(produtoInsumo);
        MarcarComoAtualizado();
    }

    public void RemoverInsumo(int insumoId)
    {
        var insumo = _insumos.FirstOrDefault(i => i.InsumoId == insumoId);
        if (insumo == null)
            throw new InvalidOperationException("Insumo não encontrado no produto.");

        _insumos.Remove(insumo);
        MarcarComoAtualizado();
    }

    private void DefinirNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do produto não pode ser vazio.", nameof(nome));

        if (nome.Length > 120)
            throw new ArgumentException("Nome do produto não pode ter mais que 120 caracteres.", nameof(nome));

        Nome = nome.Trim();
    }

    private void DefinirDimensoes(int altura, int largura)
    {
        if (altura <= 0)
            throw new ArgumentException("Altura deve ser maior que zero.", nameof(altura));

        if (largura <= 0)
            throw new ArgumentException("Largura deve ser maior que zero.", nameof(largura));

        AlturaMm = altura;
        LarguraMm = largura;
    }

    private void DefinirTempoCortePadrao(decimal tempo)
    {
        if (tempo < 0)
            throw new ArgumentException("Tempo de corte não pode ser negativo.", nameof(tempo));

        TempoCortePadraoMinutos = tempo;
    }
}