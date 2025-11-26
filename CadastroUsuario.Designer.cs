namespace Trabalho
{
    partial class CadastroUsuario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblAvisoCargo = new Label();
            lblCargo = new Label();
            cboCargo = new ComboBox();
            lblAvisoSenha = new Label();
            lblAvisoUsuario = new Label();
            txtEmail = new TextBox();
            txtNome = new TextBox();
            txtSenha = new TextBox();
            txtNomeUsuario = new TextBox();
            lblUsuarioSalvo = new Label();
            mskTelefone = new MaskedTextBox();
            btnSalvarUsuario = new Button();
            lblTelefone = new Label();
            lblEmail = new Label();
            lblNome = new Label();
            lblSenhaUsuario = new Label();
            lblNomeUsuario = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblAvisoCargo);
            panel1.Controls.Add(lblCargo);
            panel1.Controls.Add(cboCargo);
            panel1.Controls.Add(lblAvisoSenha);
            panel1.Controls.Add(lblAvisoUsuario);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtNomeUsuario);
            panel1.Controls.Add(lblUsuarioSalvo);
            panel1.Controls.Add(mskTelefone);
            panel1.Controls.Add(btnSalvarUsuario);
            panel1.Controls.Add(lblTelefone);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblNome);
            panel1.Controls.Add(lblSenhaUsuario);
            panel1.Controls.Add(lblNomeUsuario);
            panel1.Location = new Point(23, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(544, 366);
            panel1.TabIndex = 0;
            // 
            // lblAvisoCargo
            // 
            lblAvisoCargo.AutoSize = true;
            lblAvisoCargo.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAvisoCargo.ForeColor = Color.Red;
            lblAvisoCargo.Location = new Point(112, 102);
            lblAvisoCargo.Name = "lblAvisoCargo";
            lblAvisoCargo.Size = new Size(98, 13);
            lblAvisoCargo.TabIndex = 25;
            lblAvisoCargo.Text = "Selecione um cargo\r\n";
            lblAvisoCargo.Visible = false;
            // 
            // lblCargo
            // 
            lblCargo.AutoSize = true;
            lblCargo.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCargo.Location = new Point(68, 102);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(38, 13);
            lblCargo.TabIndex = 24;
            lblCargo.Text = "Cargo";
            // 
            // cboCargo
            // 
            cboCargo.FormattingEnabled = true;
            cboCargo.Items.AddRange(new object[] { "Gerente", "Vendedor", "Operador de Caixa" });
            cboCargo.Location = new Point(68, 118);
            cboCargo.Name = "cboCargo";
            cboCargo.Size = new Size(121, 23);
            cboCargo.TabIndex = 23;
            // 
            // lblAvisoSenha
            // 
            lblAvisoSenha.AutoSize = true;
            lblAvisoSenha.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAvisoSenha.ForeColor = Color.Red;
            lblAvisoSenha.Location = new Point(194, 59);
            lblAvisoSenha.Name = "lblAvisoSenha";
            lblAvisoSenha.Size = new Size(134, 13);
            lblAvisoSenha.TabIndex = 21;
            lblAvisoSenha.Text = "\"Senha\" não pode ser vazia";
            lblAvisoSenha.Visible = false;
            // 
            // lblAvisoUsuario
            // 
            lblAvisoUsuario.AutoSize = true;
            lblAvisoUsuario.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAvisoUsuario.ForeColor = Color.Red;
            lblAvisoUsuario.Location = new Point(194, 15);
            lblAvisoUsuario.Name = "lblAvisoUsuario";
            lblAvisoUsuario.Size = new Size(188, 13);
            lblAvisoUsuario.TabIndex = 20;
            lblAvisoUsuario.Text = "\"Nome de Usuario\" não pode ser vazio";
            lblAvisoUsuario.Visible = false;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(68, 208);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(370, 23);
            txtEmail.TabIndex = 17;
            txtEmail.KeyUp += txtEmail_KeyUp;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(67, 164);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(371, 23);
            txtNome.TabIndex = 16;
            txtNome.KeyUp += txtNome_KeyUp;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(68, 77);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(371, 23);
            txtSenha.TabIndex = 15;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // txtNomeUsuario
            // 
            txtNomeUsuario.Location = new Point(67, 33);
            txtNomeUsuario.Name = "txtNomeUsuario";
            txtNomeUsuario.Size = new Size(371, 23);
            txtNomeUsuario.TabIndex = 14;
            txtNomeUsuario.KeyUp += txtNomeUsuario_KeyUp;
            // 
            // lblUsuarioSalvo
            // 
            lblUsuarioSalvo.AutoSize = true;
            lblUsuarioSalvo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuarioSalvo.Location = new Point(194, 289);
            lblUsuarioSalvo.Name = "lblUsuarioSalvo";
            lblUsuarioSalvo.Size = new Size(79, 15);
            lblUsuarioSalvo.TabIndex = 13;
            lblUsuarioSalvo.Text = "Usuario Salvo";
            lblUsuarioSalvo.Visible = false;
            // 
            // mskTelefone
            // 
            mskTelefone.Location = new Point(68, 252);
            mskTelefone.Mask = "(99) 0 0000-0000";
            mskTelefone.Name = "mskTelefone";
            mskTelefone.Size = new Size(370, 23);
            mskTelefone.TabIndex = 12;
            mskTelefone.KeyUp += msktelefone_KeyUp;
            // 
            // btnSalvarUsuario
            // 
            btnSalvarUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvarUsuario.Location = new Point(413, 289);
            btnSalvarUsuario.Name = "btnSalvarUsuario";
            btnSalvarUsuario.Size = new Size(85, 33);
            btnSalvarUsuario.TabIndex = 11;
            btnSalvarUsuario.Text = "Salvar";
            btnSalvarUsuario.UseVisualStyleBackColor = true;
            btnSalvarUsuario.Click += btnSalvarUsuario_Click;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefone.Location = new Point(68, 234);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(52, 15);
            lblTelefone.TabIndex = 9;
            lblTelefone.Text = "Telefone";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(68, 190);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(68, 146);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome";
            // 
            // lblSenhaUsuario
            // 
            lblSenhaUsuario.AutoSize = true;
            lblSenhaUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenhaUsuario.Location = new Point(70, 59);
            lblSenhaUsuario.Name = "lblSenhaUsuario";
            lblSenhaUsuario.Size = new Size(40, 15);
            lblSenhaUsuario.TabIndex = 2;
            lblSenhaUsuario.Text = "Senha";
            // 
            // lblNomeUsuario
            // 
            lblNomeUsuario.AutoSize = true;
            lblNomeUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeUsuario.Location = new Point(69, 15);
            lblNomeUsuario.Name = "lblNomeUsuario";
            lblNomeUsuario.Size = new Size(99, 15);
            lblNomeUsuario.TabIndex = 0;
            lblNomeUsuario.Text = "Nome de Usuario";
            // 
            // CadastroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "CadastroUsuario";
            Text = "CadastroUsuario";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblSenhaUsuario;
        private Label lblEmail;
        private Label lblNome;
        private Button btnSalvarUsuario;
        private Label lblTelefone;
        private Label lblUsuarioSalvo;
        private Label lblNomeUsuario;
        private TextBox txtEmail;
        private TextBox txtNome;
        private TextBox txtSenha;
        private TextBox txtNomeUsuario;
        private MaskedTextBox mskTelefone;
        private Label lblAvisoUsuario;
        private CheckBox chkCaixa;
        private Label lblAvisoSenha;
        private GroupBox grpSelecaoCargo;
        private ComboBox cboCargo;
        private Label lblCargo;
        private Label lblAvisoCargo;
    }
}