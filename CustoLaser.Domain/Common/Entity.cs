namespace CustoLaser.Domain.Common;

public abstract class Entity
{
    public int Id { get; protected set; }
    public DateTime DataCadastro { get; protected set; }
    public DateTime? DataAtualizacao { get; protected set; }

    protected Entity()
    {
        DataCadastro = DateTime.UtcNow;
    }

    public void MarcarComoAtualizado()
    {
        DataAtualizacao = DateTime.UtcNow;
    }
}

