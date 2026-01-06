namespace CustoLaser.Domain.Models
{
    public class CategorieParameter
    {
        public int Id { get; set; }  // ← Convenção EF Core
        public int CategoriaParametroId { get => Id; set => Id = value; }  // ← Compatibilidade

        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime DataCadastro { get; set; } = DateTime.Now;

        public ICollection<ParameterSystem> Parametros { get; set; } = new List<ParameterSystem>();
    }
}


