using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Trabalho
{
    public partial class FormRelatorioProdutos : Form
    {
        public FormRelatorioProdutos()
        {
            InitializeComponent();
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            lstProdutos.Items.Clear();

            using (var db = new Repository())
            {
                // Consulta aos produtos
                var produtos = db.Produtos
                    .Include(p => p.Categoria)  // Caso o produto tenha uma categoria
                    .ToList();

                // Adicionando os títulos na lista
                lstProdutos.Items.Add("NOME                | PREÇO   | ESTOQUE | CATEGORIA");
                lstProdutos.Items.Add(new String('-', 70));

                // Loop para preencher os dados dos produtos
                foreach (var p in produtos)
                {
                    String categoria = p.Categoria?.Nome ?? "—";  // Caso o produto tenha categoria

                    lstProdutos.Items.Add(
                        $"{p.Nome,-20} | {p.Preco,-7:C} | {p.Estoque,-7} | {categoria}"
                    );
                }
            }
        }

        private void InitializeComponent()
        {
            lstProdutos = new ListBox();
            SuspendLayout();
            // 
            // lstProdutos
            // 
            lstProdutos.Font = new Font("Consolas", 9.75F);
            lstProdutos.FormattingEnabled = true;
            lstProdutos.ItemHeight = 15;
            lstProdutos.Location = new Point(4, 1);
            lstProdutos.Name = "lstProdutos";
            lstProdutos.Size = new Size(661, 439);
            lstProdutos.TabIndex = 0;
            // 
            // FormRelatorioProdutos
            // 
            ClientSize = new Size(661, 434);
            Controls.Add(lstProdutos);
            Name = "FormRelatorioProdutos";
            Text = "Relatório dos produtos";
            ResumeLayout(false);

        }
        private ListBox lstProdutos;
    }
}
