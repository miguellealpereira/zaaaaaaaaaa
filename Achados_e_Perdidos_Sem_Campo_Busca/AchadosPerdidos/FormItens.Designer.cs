namespace AchadosPerdidos
{
    partial class FormItens
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblDescricao = new System.Windows.Forms.Label();
            txtDescricao = new System.Windows.Forms.TextBox();
            lblLocal = new System.Windows.Forms.Label();
            txtLocal = new System.Windows.Forms.TextBox();
            lblEncontradoPor = new System.Windows.Forms.Label();
            txtEncontradoPor = new System.Windows.Forms.TextBox();
            lblCategoria = new System.Windows.Forms.Label();
            cmbCategoria = new System.Windows.Forms.ComboBox();
            lblData = new System.Windows.Forms.Label();
            dtpData = new System.Windows.Forms.DateTimePicker();
            lblStatusTitulo = new System.Windows.Forms.Label();
            txtStatus = new System.Windows.Forms.TextBox();
            btnNovo = new System.Windows.Forms.Button();
            btnIncluir = new System.Windows.Forms.Button();
            btnAlterar = new System.Windows.Forms.Button();
            btnExcluir = new System.Windows.Forms.Button();
            btnRegistrarRetirada = new System.Windows.Forms.Button();
            btnHistorico = new System.Windows.Forms.Button();
            dgvItens = new System.Windows.Forms.DataGridView();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)dgvItens).BeginInit();
            SuspendLayout();
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.Location = new System.Drawing.Point(32, 143);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new System.Drawing.Size(61, 15);
            lblDescricao.TabIndex = 0;
            lblDescricao.Text = "Descrição:";
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new System.Drawing.Point(134, 140);
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new System.Drawing.Size(300, 23);
            txtDescricao.TabIndex = 0;
            // 
            // lblLocal
            // 
            lblLocal.AutoSize = true;
            lblLocal.Location = new System.Drawing.Point(32, 185);
            lblLocal.Name = "lblLocal";
            lblLocal.Size = new System.Drawing.Size(38, 15);
            lblLocal.TabIndex = 1;
            lblLocal.Text = "Local:";
            // 
            // txtLocal
            // 
            txtLocal.Location = new System.Drawing.Point(134, 182);
            txtLocal.Name = "txtLocal";
            txtLocal.Size = new System.Drawing.Size(300, 23);
            txtLocal.TabIndex = 1;
            // 
            // lblEncontradoPor
            // 
            lblEncontradoPor.AutoSize = true;
            lblEncontradoPor.Location = new System.Drawing.Point(32, 228);
            lblEncontradoPor.Name = "lblEncontradoPor";
            lblEncontradoPor.Size = new System.Drawing.Size(92, 15);
            lblEncontradoPor.TabIndex = 2;
            lblEncontradoPor.Text = "Encontrado por:";
            // 
            // txtEncontradoPor
            // 
            txtEncontradoPor.Location = new System.Drawing.Point(134, 220);
            txtEncontradoPor.Name = "txtEncontradoPor";
            txtEncontradoPor.Size = new System.Drawing.Size(300, 23);
            txtEncontradoPor.TabIndex = 2;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new System.Drawing.Point(493, 135);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new System.Drawing.Size(61, 15);
            lblCategoria.TabIndex = 3;
            lblCategoria.Text = "Categoria:";
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCategoria.Items.AddRange(new object[] { "Roupa", "Material", "Eletrônico", "Documento", "Acessório", "Outros" });
            cmbCategoria.Location = new System.Drawing.Point(560, 135);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new System.Drawing.Size(180, 23);
            cmbCategoria.TabIndex = 3;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Location = new System.Drawing.Point(499, 185);
            lblData.Name = "lblData";
            lblData.Size = new System.Drawing.Size(34, 15);
            lblData.TabIndex = 4;
            lblData.Text = "Data:";
            // 
            // dtpData
            // 
            dtpData.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpData.Location = new System.Drawing.Point(560, 177);
            dtpData.Name = "dtpData";
            dtpData.Size = new System.Drawing.Size(180, 23);
            dtpData.TabIndex = 4;
            // 
            // lblStatusTitulo
            // 
            lblStatusTitulo.AutoSize = true;
            lblStatusTitulo.Location = new System.Drawing.Point(499, 220);
            lblStatusTitulo.Name = "lblStatusTitulo";
            lblStatusTitulo.Size = new System.Drawing.Size(42, 15);
            lblStatusTitulo.TabIndex = 5;
            lblStatusTitulo.Text = "Status:";
            // 
            // txtStatus
            // 
            txtStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            txtStatus.Location = new System.Drawing.Point(560, 220);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new System.Drawing.Size(180, 23);
            txtStatus.TabIndex = 6;
            txtStatus.TabStop = false;
            txtStatus.Text = "Disponível";
            // 
            // btnNovo
            // 
            btnNovo.Location = new System.Drawing.Point(32, 276);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new System.Drawing.Size(90, 30);
            btnNovo.TabIndex = 5;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnIncluir
            // 
            btnIncluir.Location = new System.Drawing.Point(134, 276);
            btnIncluir.Name = "btnIncluir";
            btnIncluir.Size = new System.Drawing.Size(90, 30);
            btnIncluir.TabIndex = 6;
            btnIncluir.Text = "Incluir";
            btnIncluir.UseVisualStyleBackColor = true;
            btnIncluir.Click += btnIncluir_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new System.Drawing.Point(244, 276);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new System.Drawing.Size(90, 30);
            btnAlterar.TabIndex = 7;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new System.Drawing.Point(351, 276);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new System.Drawing.Size(90, 30);
            btnExcluir.TabIndex = 8;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnRegistrarRetirada
            // 
            btnRegistrarRetirada.Location = new System.Drawing.Point(560, 276);
            btnRegistrarRetirada.Name = "btnRegistrarRetirada";
            btnRegistrarRetirada.Size = new System.Drawing.Size(180, 30);
            btnRegistrarRetirada.TabIndex = 9;
            btnRegistrarRetirada.Text = "Registrar Retirada";
            btnRegistrarRetirada.UseVisualStyleBackColor = true;
            btnRegistrarRetirada.Click += btnRegistrarRetirada_Click;
            // 
            // btnHistorico
            // 
            btnHistorico.Location = new System.Drawing.Point(0, 0);
            btnHistorico.Name = "btnHistorico";
            btnHistorico.Size = new System.Drawing.Size(75, 23);
            btnHistorico.TabIndex = 10;
            // 
            // dgvItens
            // 
            dgvItens.AllowUserToAddRows = false;
            dgvItens.AllowUserToDeleteRows = false;
            dgvItens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItens.Location = new System.Drawing.Point(32, 338);
            dgvItens.MultiSelect = false;
            dgvItens.Name = "dgvItens";
            dgvItens.ReadOnly = true;
            dgvItens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvItens.Size = new System.Drawing.Size(720, 280);
            dgvItens.TabIndex = 11;
            dgvItens.CellClick += dgvItens_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 27F);
            label1.ForeColor = System.Drawing.Color.Red;
            label1.Location = new System.Drawing.Point(176, 32);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(398, 48);
            label1.TabIndex = 12;
            label1.Text = "ACHADOS E PERDIDOS ";
            // 
            // FormItens
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            ClientSize = new System.Drawing.Size(764, 643);
            Controls.Add(label1);
            Controls.Add(lblDescricao);
            Controls.Add(txtDescricao);
            Controls.Add(lblLocal);
            Controls.Add(txtLocal);
            Controls.Add(lblEncontradoPor);
            Controls.Add(txtEncontradoPor);
            Controls.Add(lblCategoria);
            Controls.Add(cmbCategoria);
            Controls.Add(lblData);
            Controls.Add(dtpData);
            Controls.Add(lblStatusTitulo);
            Controls.Add(txtStatus);
            Controls.Add(btnNovo);
            Controls.Add(btnIncluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnExcluir);
            Controls.Add(btnRegistrarRetirada);
            Controls.Add(btnHistorico);
            Controls.Add(dgvItens);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormItens";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Cadastro de Itens";
            Load += FormItens_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItens).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.Label lblLocal;
        private System.Windows.Forms.TextBox txtLocal;
        private System.Windows.Forms.Label lblEncontradoPor;
        private System.Windows.Forms.TextBox txtEncontradoPor;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.Label lblStatusTitulo;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnIncluir;
        private System.Windows.Forms.Button btnAlterar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnRegistrarRetirada;
        private System.Windows.Forms.Button btnHistorico;
        private System.Windows.Forms.DataGridView dgvItens;
        private System.Windows.Forms.Label label1;
    }
}
