namespace RecuperacaoDados1
{
    partial class MainForm
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            comboDiscos = new ComboBox();
            btnListarDiscos = new Button();
            btnConectar = new Button();
            btnScanArquivos = new Button();
            btnScanParticoes = new Button();
            btnParar = new Button();
            barraProgresso = new ProgressBar();
            lblPorcentagem = new Label();
            txtLog = new RichTextBox();
            lblDisco = new Label();
            lblProg = new Label();
            SuspendLayout();
            // 
            // comboDiscos
            // 
            comboDiscos.BackColor = Color.White;
            comboDiscos.DropDownStyle = ComboBoxStyle.DropDownList;
            comboDiscos.FormattingEnabled = true;
            comboDiscos.Location = new Point(20, 45);
            comboDiscos.Name = "comboDiscos";
            comboDiscos.Size = new Size(419, 23);
            comboDiscos.TabIndex = 0;
            // 
            // btnListarDiscos
            // 
            btnListarDiscos.BackColor = Color.Gray;
            btnListarDiscos.Cursor = Cursors.Hand;
            btnListarDiscos.FlatStyle = FlatStyle.Flat;
            btnListarDiscos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnListarDiscos.ForeColor = Color.White;
            btnListarDiscos.Location = new Point(454, 43);
            btnListarDiscos.Name = "btnListarDiscos";
            btnListarDiscos.Size = new Size(100, 30);
            btnListarDiscos.TabIndex = 1;
            btnListarDiscos.Text = "Listar discos";
            btnListarDiscos.UseVisualStyleBackColor = false;
            btnListarDiscos.Click += BtnListarDiscos_Click;
            // 
            // btnConectar
            // 
            btnConectar.BackColor = Color.DodgerBlue;
            btnConectar.Cursor = Cursors.Hand;
            btnConectar.FlatStyle = FlatStyle.Flat;
            btnConectar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConectar.ForeColor = Color.White;
            btnConectar.Location = new Point(570, 43);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(150, 30);
            btnConectar.TabIndex = 2;
            btnConectar.Text = "CONECTAR (Admin)";
            btnConectar.UseVisualStyleBackColor = false;
            btnConectar.Click += BtnConectar_Click;
            // 
            // btnScanArquivos
            // 
            btnScanArquivos.BackColor = Color.SeaGreen;
            btnScanArquivos.Cursor = Cursors.Hand;
            btnScanArquivos.Enabled = false;
            btnScanArquivos.FlatStyle = FlatStyle.Flat;
            btnScanArquivos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnScanArquivos.ForeColor = Color.White;
            btnScanArquivos.Location = new Point(20, 100);
            btnScanArquivos.Name = "btnScanArquivos";
            btnScanArquivos.Size = new Size(200, 40);
            btnScanArquivos.TabIndex = 3;
            btnScanArquivos.Text = "1. Recuperar Arquivos";
            btnScanArquivos.UseVisualStyleBackColor = false;
            btnScanArquivos.Click += BtnScanArquivos_Click;
            // 
            // btnScanParticoes
            // 
            btnScanParticoes.BackColor = Color.Orange;
            btnScanParticoes.Cursor = Cursors.Hand;
            btnScanParticoes.Enabled = false;
            btnScanParticoes.FlatStyle = FlatStyle.Flat;
            btnScanParticoes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnScanParticoes.ForeColor = Color.White;
            btnScanParticoes.Location = new Point(239, 100);
            btnScanParticoes.Name = "btnScanParticoes";
            btnScanParticoes.Size = new Size(200, 40);
            btnScanParticoes.TabIndex = 4;
            btnScanParticoes.Text = "2. Analisar Partições";
            btnScanParticoes.UseVisualStyleBackColor = false;
            btnScanParticoes.Click += BtnScanParticoes_Click;
            // 
            // btnParar
            // 
            btnParar.BackColor = Color.DarkRed;
            btnParar.Cursor = Cursors.Hand;
            btnParar.Enabled = false;
            btnParar.FlatStyle = FlatStyle.Flat;
            btnParar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnParar.ForeColor = Color.White;
            btnParar.Location = new Point(454, 100);
            btnParar.Name = "btnParar";
            btnParar.Size = new Size(140, 40);
            btnParar.TabIndex = 5;
            btnParar.Text = "PARAR";
            btnParar.UseVisualStyleBackColor = false;
            btnParar.Click += BtnParar_Click;
            // 
            // barraProgresso
            // 
            barraProgresso.Location = new Point(20, 207);
            barraProgresso.Name = "barraProgresso";
            barraProgresso.Size = new Size(790, 25);
            barraProgresso.TabIndex = 6;
            // 
            // lblPorcentagem
            // 
            lblPorcentagem.AutoSize = true;
            lblPorcentagem.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblPorcentagem.Location = new Point(761, 175);
            lblPorcentagem.Name = "lblPorcentagem";
            lblPorcentagem.Size = new Size(49, 18);
            lblPorcentagem.TabIndex = 7;
            lblPorcentagem.Text = "0,00%";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.Black;
            txtLog.Font = new Font("Consolas", 10F);
            txtLog.ForeColor = Color.Lime;
            txtLog.Location = new Point(20, 247);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(790, 370);
            txtLog.TabIndex = 8;
            txtLog.Text = "";
            // 
            // lblDisco
            // 
            lblDisco.AutoSize = true;
            lblDisco.ForeColor = Color.LightGray;
            lblDisco.Location = new Point(20, 20);
            lblDisco.Name = "lblDisco";
            lblDisco.Size = new Size(144, 15);
            lblDisco.TabIndex = 9;
            lblDisco.Text = "Discos Físicos Detectados:";
            // 
            // lblProg
            // 
            lblProg.AutoSize = true;
            lblProg.Location = new Point(20, 175);
            lblProg.Name = "lblProg";
            lblProg.Size = new Size(62, 15);
            lblProg.TabIndex = 10;
            lblProg.Text = "Progresso:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(850, 650);
            Controls.Add(lblProg);
            Controls.Add(lblDisco);
            Controls.Add(txtLog);
            Controls.Add(lblPorcentagem);
            Controls.Add(barraProgresso);
            Controls.Add(btnParar);
            Controls.Add(btnScanParticoes);
            Controls.Add(btnScanArquivos);
            Controls.Add(btnConectar);
            Controls.Add(btnListarDiscos);
            Controls.Add(comboDiscos);
            ForeColor = Color.White;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Recuperação de arquivos SB";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        // Declaração dos controles para acesso no MainForm.cs
        private System.Windows.Forms.ComboBox comboDiscos;
        private System.Windows.Forms.Button btnListarDiscos;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Button btnScanArquivos;
        private System.Windows.Forms.Button btnScanParticoes;
        private System.Windows.Forms.Button btnParar;
        private System.Windows.Forms.ProgressBar barraProgresso;
        private System.Windows.Forms.Label lblPorcentagem;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.Label lblDisco;
        private System.Windows.Forms.Label lblProg;
    }
}