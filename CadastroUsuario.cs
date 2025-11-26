using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho
{
    public partial class CadastroUsuario : Form
    {
        private static CadastroUsuario _instance;
        public CadastroUsuario()
        {
            InitializeComponent();
        }
        public static CadastroUsuario GetInstance()
        {
            if (_instance == null)
            {
                _instance = new CadastroUsuario();
            }
            return _instance;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtNomeUsuario_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
            }
        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtNome.Focus();
            }
        }

        private void txtNome_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmail.Focus();
            }
        }

        private void txtEmail_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                mskTelefone.Focus();
            }
        }

        private async void btnSalvarUsuario_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtNomeUsuario.Text))
            {
                lblAvisoUsuario.Visible = true;
                txtNomeUsuario.Clear();
                txtNomeUsuario.Focus();
                return;
            }
            if (String.IsNullOrWhiteSpace(txtSenha.Text))
            {
                lblAvisoSenha.Visible = true;
                txtSenha.Clear();
                txtSenha.Focus();
                return;
            }
            if (String.IsNullOrWhiteSpace(cboCargo.Text)) 
            {
                lblAvisoCargo.Visible = true;
             
            }
            else 
            {
                Credencial credencial = new Credencial();
                credencial.Nome = txtNomeUsuario.Text;
                credencial.Senha = txtSenha.Text;
                credencial.Cargo = cboCargo.Text;

                Usuario usuario = new Usuario();
                usuario.Nome = txtNome.Text;
                usuario.Email = txtEmail.Text;
                usuario.Telefone = mskTelefone.Text;
                usuario.Credencial = credencial;

                UsuarioRepository.SaveOrUpdate(usuario);
                lblUsuarioSalvo.Visible = true;
                txtNome.Clear();
                txtEmail.Clear();
                txtSenha.Clear();
                mskTelefone.Clear();
                txtNomeUsuario.Clear();
                txtNomeUsuario.Focus();  
                lblUsuarioSalvo.Visible = true;

                await Task.Delay(3000);
                lblUsuarioSalvo.Visible = false;

            }
        }

        private void msktelefone_KeyUp(object sender, KeyEventArgs e)
        {

        }
       

    }
}
