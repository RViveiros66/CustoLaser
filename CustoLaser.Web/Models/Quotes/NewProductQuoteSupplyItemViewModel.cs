using System.ComponentModel.DataAnnotations;
using CustoLaser.Domain.Enums;

namespace CustoLaser.Web.Models.Quotes
{
    public class NewProductQuoteSupplyItemViewModel
    {
        [Required(ErrorMessage = "Selecione um insumo.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um insumo válido.")]
        public int? SupplyId { get; set; }

        [Required(ErrorMessage = "Informe a quantidade.")]
        [Range(0.0000001, double.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
        public decimal? Quantidade { get; set; }

        [Required(ErrorMessage = "Selecione a unidade de medida.")]
        public UnidadeMedida? UnidadeMedida { get; set; }
    }
}

