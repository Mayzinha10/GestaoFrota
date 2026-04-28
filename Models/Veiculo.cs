using System;
using System.Text.Json.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace GestaoFrota.Models
{
    // Configurando polimorfismo para o System.Text.Json
    [JsonDerivedType(typeof(Carro), typeDiscriminator: "carro")]
    [JsonDerivedType(typeof(Caminhao), typeDiscriminator: "caminhao")] // Corrigido: PascalCase em Caminhao
    public abstract class Veiculo
    {
        public Guid Id { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }

        private int _ano;
        public int Ano
        {
            get => _ano;
            set
            {
                // Removido o ';' do final do IF e corrigida a lógica
                if (value < 1900 || value > DateTime.Now.Year + 1)
                {
                    throw new ArgumentException("Ano do veículo inválido.");
                }
                _ano = value;
            }
        }

        public decimal ValorDiariaBase { get; set; }

        // Construtor corrigido: removido ';' e corrigidas as atribuições
        protected Veiculo(string placa, string modelo, int ano, decimal valorDiariaBase)
        {
            Id = Guid.NewGuid();
            Placa = placa;
            Modelo = modelo;
            Ano = ano;
            ValorDiariaBase = valorDiariaBase;
        }

        public abstract decimal CalcularCustoAluguel(int dias);

        public virtual string ObterDescricao() => $"{Modelo} ({Ano}) - Placa: {Placa}";
    }
}