namespace CustoLaser.Domain.Models
{
    public class ParametroCategoria
    {
        public int ParametroCategoriaId { get; set; }
        public string Nome { get; set; } = string.Empty;

        public ICollection<ParametroSistema> Parametros { get; set; }
            = new List<ParametroSistema>();
    }
}

