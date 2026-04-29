using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using teste.models;

namespace teste
{
    public partial class EMRequestForm : Form
    {
        private Ativos _ativoGlobal;
        MUNDIAL2Entities ctx = new MUNDIAL2Entities();
        public EMRequestForm()
        {
            InitializeComponent();
        }

        
        public EMRequestForm(Ativos ativo) {
            InitializeComponent();
            ativo.NomeAtivo.alert();

            _ativoGlobal = ativo;

            lblSN.Text = ativo.AtivoNS;
            lblNome.Text = ativo.NomeAtivo;
           
            var departamentoLocalizacao = ctx.DepartamentoLocalizacao.Where(DepartamentoLocalizacao => DepartamentoLocalizacao.ID == ativo.DepartamentoLocalizacaoId).FirstOrDefault();
            var departamento = ctx.Departamentos.Where(Departamento => Departamento.ID == departamentoLocalizacao.DepartamentoId).FirstOrDefault();

            lblDepartment.Text = departamento.Nome;

            // Vincula a lista de prioridades com ID e Nome para que ValueMember funcione
            var priorities = ctx.Prioridades.Select(p => new { p.ID, p.Nome }).ToList();
            cbxPriority.DisplayMember = "Nome";
            cbxPriority.ValueMember = "ID";
            cbxPriority.DataSource = priorities;

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
           
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            // Verifica primeiro se já existe manutenção aberta
            var ManutencaoAberta = _ativoGlobal.ManutencoesEmergencia.Where(b => b.MEDataTermino == null).Any();
            if (ManutencaoAberta) {
                "Esse ativo ainda esta aberto!".alert();
                return;
            }

            if (cbxPriority.SelectedValue == null)
            {
                "Por favor, selecione uma prioridade.".alert();
                return;
            }

            // Leitura robusta do SelectedValue para long
            long idSelecionado;
            var sel = cbxPriority.SelectedValue;
            if (sel is long lv)
            {
                idSelecionado = lv;
            }
            else if (sel is int iv)
            {
                idSelecionado = iv;
            }
            else if (long.TryParse(sel.ToString(), out var parsed))
            {
                idSelecionado = parsed;
            }
            else
            {
                "Por favor, selecione uma prioridade válida.".alert();
                return;
            }

            var ativoId = _ativoGlobal.ID;
            var novaManutencao = new ManutencoesEmergencia();
            
            var prioridade = idSelecionado;
            var DescricaoEmergencia = tbxDescription.Text;
            var OutrasConsideracoes = tbxOther.Text;

            new EMDetails(_ativoGlobal, prioridade, DescricaoEmergencia, OutrasConsideracoes).Show();



        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            //var respostaSair = MessageBox.Show("Dseja realmente fechar essa guia?", "Alerta", MessageBoxButtons.YesNo);
            //if (respostaSair == DialogResult.Yes)
            //{
            //    this.Close();
            //}
            //new ResponsavelForm().Show(); 
            //new EMDetails(_ativoGlobal).Show();

        }

        private void cbxPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
