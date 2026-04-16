using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using teste.models;

namespace teste
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtbPassword.PasswordChar= '*';

            //tab na sequencia certa
            txtbUsername.TabIndex = 0;
            txtbPassword.TabIndex = 1;
            btnOK.TabIndex = 2;
            btnCancel.TabIndex = 3;

            StartPosition = FormStartPosition.CenterScreen;//boa pratica
        }

        MUNDIAL2Entities ctx = new MUNDIAL2Entities();
        private void btnOK_Click(object sender, EventArgs e)
        {
            var usuario = ctx.Empregados.FirstOrDefault(x=> x.Usuario == txtbUsername.Text && x.Senha == txtbPassword.Text);

            if (usuario == null) {
                "Usuario ou senha incorretos".alert();
                return;
            }

            Dados.UserLogado = usuario;

            this.Hide();//esconde o formulario
            if (usuario.isAdmin == true)
            {
                new GerenteForm().Show();
            }
            else { 
                new ResponsavelForm().Show();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            var respostaSair = MessageBox.Show("Dseja realmente fechar essa aplicação?", "Alerta", MessageBoxButtons.YesNo);
            if (respostaSair == DialogResult.Yes)
            {
                this.Close();
            }


        }
    }
}
