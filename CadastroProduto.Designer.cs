namespace Trabalho
{
    partial class CadastroProduto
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
            pnlCadastroProduto = new Panel();
            btnSalvar = new Button();
            txtDescricaoProduto = new TextBox();
            txtQuantidadeProduto = new TextBox();
            txtPrecoUnitarioProduto = new TextBox();
            lblDescricaoProduto = new Label();
            lblQuantidadeProduto = new Label();
            lblPrecoUnitario = new Label();
            cboCategoria = new ComboBox();
            cboCategoriaProduto = new Label();
            lblEstoqueMinimoProduto = new Label();
            txtEstoqueMinimo = new TextBox();
            chkEstado = new CheckBox();
            lblEstado = new Label();
            pnlCadastroProduto.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCadastroProduto
            // 
            pnlCadastroProduto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCadastroProduto.Controls.Add(lblEstado);
            pnlCadastroProduto.Controls.Add(chkEstado);
            pnlCadastroProduto.Controls.Add(lblEstoqueMinimoProduto);
            pnlCadastroProduto.Controls.Add(txtEstoqueMinimo);
            pnlCadastroProduto.Controls.Add(cboCategoriaProduto);
            pnlCadastroProduto.Controls.Add(cboCategoria);
            pnlCadastroProduto.Controls.Add(lblPrecoUnitario);
            pnlCadastroProduto.Controls.Add(lblQuantidadeProduto);
            pnlCadastroProduto.Controls.Add(lblDescricaoProduto);
            pnlCadastroProduto.Controls.Add(txtPrecoUnitarioProduto);
            pnlCadastroProduto.Controls.Add(txtQuantidadeProduto);
            pnlCadastroProduto.Controls.Add(txtDescricaoProduto);
            pnlCadastroProduto.Controls.Add(btnSalvar);
            pnlCadastroProduto.Location = new Point(12, 12);
            pnlCadastroProduto.Name = "pnlCadastroProduto";
            pnlCadastroProduto.Size = new Size(647, 373);
            pnlCadastroProduto.TabIndex = 0;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.ControlLight;
            btnSalvar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(544, 330);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(100, 40);
            btnSalvar.TabIndex = 0;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            // 
            // txtDescricaoProduto
            // 
            txtDescricaoProduto.Location = new Point(21, 56);
            txtDescricaoProduto.Name = "txtDescricaoProduto";
            txtDescricaoProduto.Size = new Size(365, 23);
            txtDescricaoProduto.TabIndex = 1;
            // 
            // txtQuantidadeProduto
            // 
            txtQuantidadeProduto.Location = new Point(21, 128);
            txtQuantidadeProduto.Name = "txtQuantidadeProduto";
            txtQuantidadeProduto.Size = new Size(109, 23);
            txtQuantidadeProduto.TabIndex = 2;
            // 
            // txtPrecoUnitarioProduto
            // 
            txtPrecoUnitarioProduto.Location = new Point(151, 128);
            txtPrecoUnitarioProduto.Name = "txtPrecoUnitarioProduto";
            txtPrecoUnitarioProduto.Size = new Size(109, 23);
            txtPrecoUnitarioProduto.TabIndex = 3;
            // 
            // lblDescricaoProduto
            // 
            lblDescricaoProduto.AutoSize = true;
            lblDescricaoProduto.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescricaoProduto.Location = new Point(21, 33);
            lblDescricaoProduto.Name = "lblDescricaoProduto";
            lblDescricaoProduto.Size = new Size(163, 20);
            lblDescricaoProduto.TabIndex = 4;
            lblDescricaoProduto.Text = "Descrição do Produto:";
            // 
            // lblQuantidadeProduto
            // 
            lblQuantidadeProduto.AutoSize = true;
            lblQuantidadeProduto.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantidadeProduto.Location = new Point(21, 105);
            lblQuantidadeProduto.Name = "lblQuantidadeProduto";
            lblQuantidadeProduto.Size = new Size(94, 20);
            lblQuantidadeProduto.TabIndex = 5;
            lblQuantidadeProduto.Text = "Quantidade:";
            // 
            // lblPrecoUnitario
            // 
            lblPrecoUnitario.AutoSize = true;
            lblPrecoUnitario.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecoUnitario.Location = new Point(151, 105);
            lblPrecoUnitario.Name = "lblPrecoUnitario";
            lblPrecoUnitario.Size = new Size(113, 20);
            lblPrecoUnitario.TabIndex = 6;
            lblPrecoUnitario.Text = "Preco Unitário:";
            // 
            // cboCategoria
            // 
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(21, 254);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(365, 23);
            cboCategoria.TabIndex = 7;
            // 
            // cboCategoriaProduto
            // 
            cboCategoriaProduto.AutoSize = true;
            cboCategoriaProduto.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cboCategoriaProduto.Location = new Point(21, 231);
            cboCategoriaProduto.Name = "cboCategoriaProduto";
            cboCategoriaProduto.Size = new Size(76, 20);
            cboCategoriaProduto.TabIndex = 8;
            cboCategoriaProduto.Text = "Categoria";
            // 
            // lblEstoqueMinimoProduto
            // 
            lblEstoqueMinimoProduto.AutoSize = true;
            lblEstoqueMinimoProduto.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstoqueMinimoProduto.Location = new Point(277, 105);
            lblEstoqueMinimoProduto.Name = "lblEstoqueMinimoProduto";
            lblEstoqueMinimoProduto.Size = new Size(127, 20);
            lblEstoqueMinimoProduto.TabIndex = 10;
            lblEstoqueMinimoProduto.Text = "Estoque Mínimo:";
            // 
            // txtEstoqueMinimo
            // 
            txtEstoqueMinimo.Location = new Point(277, 128);
            txtEstoqueMinimo.Name = "txtEstoqueMinimo";
            txtEstoqueMinimo.Size = new Size(109, 23);
            txtEstoqueMinimo.TabIndex = 9;
            // 
            // chkEstado
            // 
            chkEstado.AutoSize = true;
            chkEstado.Location = new Point(28, 197);
            chkEstado.Name = "chkEstado";
            chkEstado.Size = new Size(54, 19);
            chkEstado.TabIndex = 11;
            chkEstado.Text = "Ativo";
            chkEstado.UseVisualStyleBackColor = true;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(28, 174);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(60, 20);
            lblEstado.TabIndex = 12;
            lblEstado.Text = "Estado:";
            // 
            // CadastroProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 397);
            Controls.Add(pnlCadastroProduto);
            Name = "CadastroProduto";
            Text = "CadastroProduto";
            pnlCadastroProduto.ResumeLayout(false);
            pnlCadastroProduto.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCadastroProduto;
        private Label lblDescricaoProduto;
        private TextBox txtPrecoUnitarioProduto;
        private TextBox txtQuantidadeProduto;
        private TextBox txtDescricaoProduto;
        private Button btnSalvar;
        private Label cboCategoriaProduto;
        private ComboBox cboCategoria;
        private Label lblPrecoUnitario;
        private Label lblQuantidadeProduto;
        private Label lblEstado;
        private CheckBox chkEstado;
        private Label lblEstoqueMinimoProduto;
        private TextBox txtEstoqueMinimo;
    }
}