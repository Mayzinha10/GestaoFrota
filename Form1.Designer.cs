namespace GestaoFrota
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbTipoVeiculo = new ComboBox();
            txtPlaca = new TextBox();
            txtValorDiaria = new TextBox();
            txtModelo = new TextBox();
            txtAno = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblEspecifico = new Label();
            btnAdicionar = new Button();
            btnRemover = new Button();
            dgvFrota = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvFrota).BeginInit();
            SuspendLayout();
            // 
            // cmbTipoVeiculo
            // 
            cmbTipoVeiculo.FormattingEnabled = true;
            cmbTipoVeiculo.Location = new Point(108, 72);
            cmbTipoVeiculo.Name = "cmbTipoVeiculo";
            cmbTipoVeiculo.Size = new Size(121, 33);
            cmbTipoVeiculo.TabIndex = 0;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(598, 78);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(94, 31);
            txtPlaca.TabIndex = 1;
            // 
            // txtValorDiaria
            // 
            txtValorDiaria.Location = new Point(325, 137);
            txtValorDiaria.Name = "txtValorDiaria";
            txtValorDiaria.Size = new Size(121, 31);
            txtValorDiaria.TabIndex = 3;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(293, 75);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(83, 31);
            txtModelo.TabIndex = 4;
            // 
            // txtAno
            // 
            txtAno.Location = new Point(452, 75);
            txtAno.Name = "txtAno";
            txtAno.Size = new Size(85, 31);
            txtAno.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(235, 75);
            label1.Name = "label1";
            label1.Size = new Size(52, 25);
            label1.TabIndex = 6;
            label1.Text = "Placa";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 75);
            label2.Name = "label2";
            label2.Size = new Size(74, 25);
            label2.TabIndex = 7;
            label2.Text = "Modelo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(401, 78);
            label3.Name = "label3";
            label3.Size = new Size(45, 25);
            label3.TabIndex = 8;
            label3.Text = "Ano";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(554, 78);
            label4.Name = "label4";
            label4.Size = new Size(38, 25);
            label4.TabIndex = 9;
            label4.Text = "KM";
            // 
            // lblEspecifico
            // 
            lblEspecifico.AutoSize = true;
            lblEspecifico.Location = new Point(245, 137);
            lblEspecifico.Name = "lblEspecifico";
            lblEspecifico.Size = new Size(59, 25);
            lblEspecifico.TabIndex = 10;
            lblEspecifico.Text = "label5";
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(216, 12);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(376, 34);
            btnAdicionar.TabIndex = 11;
            btnAdicionar.Text = "Adicionar Veículo";
            btnAdicionar.UseVisualStyleBackColor = true;
            // 
            // btnRemover
            // 
            btnRemover.Location = new Point(28, 122);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(192, 61);
            btnRemover.TabIndex = 12;
            btnRemover.Text = "Remover Selecionado";
            btnRemover.UseVisualStyleBackColor = true;
            // 
            // dgvFrota
            // 
            dgvFrota.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFrota.Location = new Point(12, 216);
            dgvFrota.Name = "dgvFrota";
            dgvFrota.RowHeadersWidth = 62;
            dgvFrota.Size = new Size(950, 222);
            dgvFrota.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 450);
            Controls.Add(dgvFrota);
            Controls.Add(btnRemover);
            Controls.Add(btnAdicionar);
            Controls.Add(lblEspecifico);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAno);
            Controls.Add(txtModelo);
            Controls.Add(txtValorDiaria);
            Controls.Add(txtPlaca);
            Controls.Add(cmbTipoVeiculo);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvFrota).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTipoVeiculo;
        private TextBox txtPlaca;
        private TextBox txtValorDiaria;
        private TextBox txtModelo;
        private TextBox txtAno;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblEspecifico;
        private Button btnAdicionar;
        private Button btnRemover;
        private DataGridView dgvFrota;
    }
}
