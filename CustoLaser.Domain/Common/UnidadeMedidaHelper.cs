using CustoLaser.Domain.Enums;

namespace CustoLaser.Domain.Common
{
    public static class UnidadeMedidaHelper
    {
        public static GrandezaMedida ObterGrandeza(UnidadeMedida unidade)
        {
            return unidade switch
            {
                UnidadeMedida.Quilograma or UnidadeMedida.Grama
                    => GrandezaMedida.Massa,

                UnidadeMedida.Litro or UnidadeMedida.Mililitro
                    => GrandezaMedida.Volume,

                UnidadeMedida.Metro or UnidadeMedida.Centimetro or UnidadeMedida.Milimetro
                    => GrandezaMedida.Comprimento,

                _ => GrandezaMedida.Contagem
            };
        }

        public static bool PodeConverterEntre(UnidadeMedida origem, UnidadeMedida destino)
        {
            if (origem == destino)
                return true;

            var grandezaOrigem = ObterGrandeza(origem);
            var grandezaDestino = ObterGrandeza(destino);

            // Não convertemos entre grandezas diferentes
            if (grandezaOrigem != grandezaDestino)
                return false;

            // Por enquanto, não suportamos conversão automática para unidades de contagem
            if (grandezaOrigem == GrandezaMedida.Contagem)
                return false;

            return true;
        }

        public static decimal ConverterQuantidade(
            decimal quantidade,
            UnidadeMedida unidadeOrigem,
            UnidadeMedida unidadeDestino)
        {
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.", nameof(quantidade));

            if (unidadeOrigem == unidadeDestino)
                return quantidade;

            if (!PodeConverterEntre(unidadeOrigem, unidadeDestino))
                throw new InvalidOperationException(
                    $"Não é possível converter de {unidadeOrigem} para {unidadeDestino}.");

            var quantidadeNaBase = ConverterParaUnidadeBase(quantidade, unidadeOrigem);
            return ConverterDaUnidadeBase(quantidadeNaBase, unidadeDestino);
        }

        // Unidade base por grandeza:
        // - Massa: Grama
        // - Volume: Mililitro
        // - Comprimento: Milímetro
        private static decimal ConverterParaUnidadeBase(decimal quantidade, UnidadeMedida unidade)
        {
            return unidade switch
            {
                // Massa (base: Grama)
                UnidadeMedida.Quilograma => quantidade * 1000m,
                UnidadeMedida.Grama => quantidade,

                // Volume (base: Mililitro)
                UnidadeMedida.Litro => quantidade * 1000m,
                UnidadeMedida.Mililitro => quantidade,

                // Comprimento (base: Milímetro)
                UnidadeMedida.Metro => quantidade * 1000m,
                UnidadeMedida.Centimetro => quantidade * 10m,
                UnidadeMedida.Milimetro => quantidade,

                _ => quantidade
            };
        }

        private static decimal ConverterDaUnidadeBase(decimal quantidadeBase, UnidadeMedida unidadeDestino)
        {
            return unidadeDestino switch
            {
                // Massa (base: Grama)
                UnidadeMedida.Quilograma => quantidadeBase / 1000m,
                UnidadeMedida.Grama => quantidadeBase,

                // Volume (base: Mililitro)
                UnidadeMedida.Litro => quantidadeBase / 1000m,
                UnidadeMedida.Mililitro => quantidadeBase,

                // Comprimento (base: Milímetro)
                UnidadeMedida.Metro => quantidadeBase / 1000m,
                UnidadeMedida.Centimetro => quantidadeBase / 10m,
                UnidadeMedida.Milimetro => quantidadeBase,

                _ => quantidadeBase
            };
        }
    }
}

