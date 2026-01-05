using CustoLaser.Domain.Enums;

namespace CustoLaser.Web.Models
{
    public class InsumoOpcaoViewModel
    {
        public int InsumoId { get; set; }
        public string Nome { get; set; } = string.Empty;

        public UnidadeMedida UnidadeBase { get; set; }
        public GrandezaMedida Grandeza { get; set; }
    }
}
