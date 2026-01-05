using System.ComponentModel.DataAnnotations;

namespace CustoLaser.Web.Models.Quotes
{
    public class QuoteSimulationViewModel
    {
        [Range(0, 1000)]
        public decimal MarginPercent { get; set; } = 30m;

        public List<QuoteItemInputViewModel> Items { get; set; } = new();

        // Result
        public List<QuoteItemResultViewModel> Results { get; set; } = new();

        public decimal TotalCost { get; set; }
        public decimal TotalSuggestedPrice { get; set; }
        public decimal TotalEstimatedProfit { get; set; }
    }

    public class QuoteItemInputViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal Quantity { get; set; } = 0m; // can be 0 (won't be included in the quote)
    }

    public class QuoteItemResultViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitCost { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitProfit { get; set; }

        public decimal TotalCost { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalProfit { get; set; }
    }
}


