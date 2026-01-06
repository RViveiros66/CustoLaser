namespace CustoLaser.Application.DTOs.Products
{
    public class CreateProductDto
    {
        public string Nome { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int AlturaMm { get; set; }
        public int LarguraMm { get; set; }
        public decimal TempoCortePadraoMinutos { get; set; }
        public int MaquinaId { get; set; }
    }
}

