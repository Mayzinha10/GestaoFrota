using System;

namespace GestaoFrota.Models
{
    // Uso de Construtores Primários (C# 12+)
    public class Carro(string placa, string modelo, int ano, decimal valorDiariaBase, int quantidadePortas)
        : Veiculo(placa, modelo, ano, valorDiariaBase)
    {
        public int QuantidadePortas { get; set; } = quantidadePortas;

        public override decimal CalcularCustoAluguel(int dias)
        {
            // O uso do sufixo 'm' em 0.10m está correto para o tipo decimal
            decimal custoBase = ValorDiariaBase * dias;
            return custoBase + (custoBase * 0.10m); // Adiciona 10% de taxa de seguro
        }

        public override string ObterDescricao() =>
            $"{base.ObterDescricao()} | Portas: {QuantidadePortas}";
    }
}