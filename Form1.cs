using System;
using System.Linq;
using System.Windows.Forms;
using GestaoFrota.Models;

namespace GestaoFrota
{
    public partial class Form1 : Form
    {
        private readonly FrotaRepository _repositorio;
        private readonly BindingSource _bindingSource;

        public Form1()
        {
            // Nota: Certifique-se de que o método InitializeComponent() exista no Form1.Designer.cs
            InitializeComponent();

            _repositorio = new FrotaRepository();
            _bindingSource = new BindingSource();

            ConfigurarFormulario();
            CarregarDados();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestão de Frota";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Expressões de coleção (C# 12) para inicializar os itens do ComboBox
            cmbTipoVeiculo.Items.Clear();
            cmbTipoVeiculo.Items.AddRange(["Carro", "Caminhão"]);
            cmbTipoVeiculo.SelectedIndex = 0;

            // Eventos
            cmbTipoVeiculo.SelectedIndexChanged += CmbTipoVeiculo_SelectedIndexChanged;
            btnAdicionar.Click += BtnAdicionar_Click;
            btnRemover.Click += BtnRemover_Click;

            // Configuração da Grid
            dgvFrota.DataSource = _bindingSource;
            dgvFrota.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFrota.ReadOnly = true;
            dgvFrota.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CmbTipoVeiculo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Atualiza o label conforme o tipo selecionado
            lblEspecifico.Text = cmbTipoVeiculo.SelectedItem?.ToString() == "Carro"
                ? "Qtd. Portas:"
                : "Capacidade Carga (Kg):";
        }

        private void CarregarDados()
        {
            // Ao atualizar o DataSource, usamos ToList() para criar uma nova referência
            // e forçar a grid a se atualizar.
            var veiculos = _repositorio.ObterTodos();
            _bindingSource.DataSource = veiculos.ToList();
            _bindingSource.ResetBindings(false);
        }

        private void BtnAdicionar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validação básica de campos vazios
                if (string.IsNullOrWhiteSpace(txtPlaca.Text) || string.IsNullOrWhiteSpace(txtModelo.Text))
                {
                    throw new Exception("Placa e Modelo são obrigatórios.");
                }

                string placa = txtPlaca.Text;
                string modelo = txtModelo.Text;
                int ano = int.Parse(txtAno.Text);
                decimal diaria = decimal.Parse(txtValorDiaria.Text);

                Veiculo novoVeiculo;

                if (cmbTipoVeiculo.SelectedItem?.ToString() == "Carro")
                {
                    int portas = int.Parse(txtEspecifico.Text);
                    novoVeiculo = new Carro(placa, modelo, ano, diaria, portas);
                }
                else
                {
                    double carga = double.Parse(txtEspecifico.Text);
                    novoVeiculo = new Caminhao(placa, modelo, ano, diaria, carga);
                }

                _repositorio.Adicionar(novoVeiculo);
                CarregarDados();
                LimparCampos();

                MessageBox.Show($"Veículo adicionado com sucesso!\nCusto p/ 5 dias: {novoVeiculo.CalcularCustoAluguel(5):C}",
                                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, insira valores numéricos válidos nos campos de Ano, Diária e Dados Específicos.",
                                "Erro de Formatação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemover_Click(object? sender, EventArgs e)
        {
            // Tenta obter o objeto Veiculo vinculado à linha selecionada
            if (dgvFrota.CurrentRow?.DataBoundItem is Veiculo veiculoSelecionado)
            {
                var confirmacao = MessageBox.Show($"Deseja remover o veículo {veiculoSelecionado.Modelo}?",
                                                 "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacao == DialogResult.Yes)
                {
                    _repositorio.Remover(veiculoSelecionado.Id);
                    CarregarDados();
                }
            }
            else
            {
                MessageBox.Show("Selecione um veículo na lista para remover.");
            }
        }

        private void LimparCampos()
        {
            txtPlaca.Clear();
            txtModelo.Clear();
            txtAno.Clear();
            txtValorDiaria.Clear();
            txtEspecifico.Clear();
            txtPlaca.Focus();
        }
    }
}
