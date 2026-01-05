using System;
using CustoLaser.Domain.Enums;

namespace CustoLaser.Domain.Models
{
    public class ParametroSistema
    {
        public int Id { get; set; }  // ← Convenção EF Core
        public int ParametroSistemaId { get => Id; set => Id = value; }  // ← Compatibilidade

        // FK para categoria
        public int CategoriaParametroId { get; set; }
        public CategoriaParametro? CategoriaParametro { get; set; }

        // Identificação
        public string Chave { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;

        // Tipo e valores
        public TipoValor TipoValor { get; set; } = TipoValor.Decimal;

        public decimal? ValorDecimal { get; set; }
        public int? ValorInteiro { get; set; }
        public string? ValorTexto { get; set; }
        public bool? ValorBooleano { get; set; }

        public bool Ativo { get; set; } = true;
        public DateTime DataAtualizacao { get; set; } = DateTime.Now;
    }
}


