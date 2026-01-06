namespace CustoLaser.Domain.Models

{
    public class Machine
    {
        public int Id { get; set; }

        public string Nome { get; set; } = null!;

        public decimal CustoHora { get; set; }

        public string? Descricao { get; set; }

        public bool Ativa { get; set; } = true;

        public ICollection<Product> Produtos { get; set; } = new List<Product>();
    }
}

