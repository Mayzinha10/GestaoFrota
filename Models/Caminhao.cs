using System;

namespace GestaoFrota.Models
{
    // Uso de Construtores Primários (C# 12+)
    public class Caminhao(string placa, string modelo, int ano, decimal valorDiariaBase, double capacidadeCargaKg)
        : Veiculo(placa, modelo, ano, valorDiariaBase)
    {
        public double CapacidadeCargaKg { get; set; } = capacidadeCargaKg;

        public override decimal CalcularCustoAluguel(int dias)
        {
            decimal custoBase = ValorDiariaBase * dias;

            // Calculando a taxa de carga: R$ 50,00 por tonelada por dia
            // Importante: Manter o cast para decimal para garantir precisão financeira
            decimal taxaCarga = (decimal)(CapacidadeCargaKg / 1000.0) * 50m * dias;

            // Retorno: Custo base + 20% de seguro + taxa por peso
            return custoBase + (custoBase * 0.20m) + taxaCarga;
        }

        public override string ObterDescricao() =>
            $"{base.ObterDescricao()} | Carga: {CapacidadeCargaKg}kg";
    }
}