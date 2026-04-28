using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace GestaoFrota.Models
{
    public class FrotaRepository
    {
        private readonly string _caminhoArquivo = "dados_frota.json";
        private List<Veiculo> _veiculos;
        private readonly JsonSerializerOptions _jsonOptions;

        public FrotaRepository()
        {
            // Importante: As opções devem ser consistentes para serialização e desserialização
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            _veiculos = CarregarDoDisco();
        }

        public void Adicionar(Veiculo veiculo)
        {
            _veiculos.Add(veiculo);
            SalvarNoDisco();
        }

        public void Remover(Guid id)
        {
            var veiculo = _veiculos.FirstOrDefault(v => v.Id == id);
            if (veiculo != null)
            {
                _veiculos.Remove(veiculo);
                SalvarNoDisco();
            }
        }

        // Retorna como IReadOnlyList ou usa AsReadOnly() para proteger a lista original
        public IEnumerable<Veiculo> ObterTodos() => _veiculos.AsReadOnly();

        private void SalvarNoDisco()
        {
            try
            {
                string json = JsonSerializer.Serialize(_veiculos, _jsonOptions);
                File.WriteAllText(_caminhoArquivo, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar dados: {ex.Message}");
            }
        }

        private List<Veiculo> CarregarDoDisco()
        {
            try
            {
                // Uso de Collection Expressions '[]' (C# 12)
                if (!File.Exists(_caminhoArquivo)) return [];

                string json = File.ReadAllText(_caminhoArquivo);
                if (string.IsNullOrWhiteSpace(json)) return [];

                return JsonSerializer.Deserialize<List<Veiculo>>(json, _jsonOptions) ?? [];
            }
            catch
            {
                // Caso o arquivo esteja corrompido, retorna uma lista vazia para não quebrar o app
                return [];
            }
        }
    }
}
