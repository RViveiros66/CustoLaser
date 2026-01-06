namespace CustoLaser.Domain.Models
{
    public class ParameterCategorie
    {
        public int ParametroCategoriaId { get; set; }
        public string Nome { get; set; } = string.Empty;

        public ICollection<ParameterSystem> Parametros { get; set; }
            = new List<ParameterSystem>();
    }
}

