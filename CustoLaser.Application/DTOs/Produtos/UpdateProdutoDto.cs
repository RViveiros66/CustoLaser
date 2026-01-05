namespace CustoLaser.Application.DTOs.Produtos
{
    public class UpdateProdutoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public int AlturaMm { get; set; }
        public int LarguraMm { get; set; }
        public decimal TempoCortePadraoMinutos { get; set; }
        public int MaquinaId { get; set; }
    }
}

