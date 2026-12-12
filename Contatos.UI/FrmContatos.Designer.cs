namespace Contatos.UI
{
    partial class FrmContatos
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
            lblId = new Label();
            txtName = new TextBox();
            txtNome = new Label();
            txtTefefone = new Label();
            txtTelefone = new TextBox();
            txtEmail = new Label();
            textBox3 = new TextBox();
            btnNovo = new Button();
            btnCadastrar = new Button();
            btnAtualizar = new Button();
            btnExcluir = new Button();
            btnRecarregar = new Button();
            dgvContatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvContatos).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.ForeColor = Color.MediumBlue;
            lblId.Location = new Point(21, 21);
            lblId.Name = "lblId";
            lblId.Size = new Size(33, 15);
            lblId.TabIndex = 0;
            lblId.Text = "ID: 1";
            lblId.Click += label1_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(21, 72);
            txtName.Name = "txtName";
            txtName.Size = new Size(318, 23);
            txtName.TabIndex = 1;
            // 
            // txtNome
            // 
            txtNome.AutoSize = true;
            txtNome.Location = new Point(21, 54);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(40, 15);
            txtNome.TabIndex = 2;
            txtNome.Text = "Nome";
            // 
            // txtTefefone
            // 
            txtTefefone.AutoSize = true;
            txtTefefone.Location = new Point(345, 54);
            txtTefefone.Name = "txtTefefone";
            txtTefefone.Size = new Size(52, 15);
            txtTefefone.TabIndex = 4;
            txtTefefone.Text = "Telefone";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(345, 72);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(190, 23);
            txtTelefone.TabIndex = 3;
            txtTelefone.TextChanged += textBox2_TextChanged_1;
            // 
            // txtEmail
            // 
            txtEmail.AutoSize = true;
            txtEmail.Location = new Point(21, 110);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(41, 15);
            txtEmail.TabIndex = 6;
            txtEmail.Text = "E-mail";
            txtEmail.Click += txtEmail_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(21, 128);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(514, 23);
            textBox3.TabIndex = 5;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // btnNovo
            // 
            btnNovo.BackColor = Color.AliceBlue;
            btnNovo.Location = new Point(21, 161);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(97, 34);
            btnNovo.TabIndex = 7;
            btnNovo.Text = "Novo / Limpar";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.MediumSeaGreen;
            btnCadastrar.ForeColor = SystemColors.ButtonHighlight;
            btnCadastrar.Location = new Point(124, 161);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(72, 34);
            btnCadastrar.TabIndex = 8;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.RoyalBlue;
            btnAtualizar.ForeColor = SystemColors.ButtonHighlight;
            btnAtualizar.Location = new Point(203, 161);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(72, 34);
            btnAtualizar.TabIndex = 9;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Firebrick;
            btnExcluir.ForeColor = SystemColors.ButtonHighlight;
            btnExcluir.Location = new Point(281, 161);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(58, 34);
            btnExcluir.TabIndex = 10;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnRecarregar
            // 
            btnRecarregar.BackColor = Color.AliceBlue;
            btnRecarregar.Location = new Point(345, 161);
            btnRecarregar.Name = "btnRecarregar";
            btnRecarregar.Size = new Size(72, 34);
            btnRecarregar.TabIndex = 11;
            btnRecarregar.Text = "Recarregar";
            btnRecarregar.UseVisualStyleBackColor = false;
            btnRecarregar.Click += btnRecarregar_Click;
            // 
            // dgvContatos
            // 
            dgvContatos.AllowUserToAddRows = false;
            dgvContatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContatos.BackgroundColor = Color.White;
            dgvContatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContatos.Location = new Point(21, 230);
            dgvContatos.MultiSelect = false;
            dgvContatos.Name = "dgvContatos";
            dgvContatos.ReadOnly = true;
            dgvContatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContatos.Size = new Size(514, 155);
            dgvContatos.TabIndex = 12;
            dgvContatos.CellContentClick += dgvContatos_CellContentClick;
            // 
            // FrmContatos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(554, 406);
            Controls.Add(dgvContatos);
            Controls.Add(btnRecarregar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAtualizar);
            Controls.Add(btnCadastrar);
            Controls.Add(btnNovo);
            Controls.Add(txtEmail);
            Controls.Add(textBox3);
            Controls.Add(txtTefefone);
            Controls.Add(txtTelefone);
            Controls.Add(txtNome);
            Controls.Add(txtName);
            Controls.Add(lblId);
            Name = "FrmContatos";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvContatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private TextBox txtName;
        private Label txtNome;
        private Label txtTefefone;
        private TextBox txtTelefone;
        private Label txtEmail;
        private TextBox textBox3;
        private Button btnNovo;
        private Button btnCadastrar;
        private Button btnAtualizar;
        private Button btnExcluir;
        private Button btnRecarregar;
        private DataGridView dgvContatos;
    }
}
