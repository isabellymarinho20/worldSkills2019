using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using teste.models;

namespace teste
{
    public partial class EMDetails : Form
    {
        MUNDIAL2Entities ctx = new MUNDIAL2Entities();
        long idAtivoGlobal;
        Ativos _ativoGlobal;
        long prioridadeGlobal;
        string descricaoEmergenciaGlobal;
        string outrasConsideracoesGlobal;
        public EMDetails(Ativos ativo, long prioridade, string DescricaoEmergencia, string OutrasConsideracoes)
        {
            InitializeComponent();
            _ativoGlobal = ativo;
            idAtivoGlobal = ativo.ID; // atribui o ID corretamente (tipo long)
            prioridadeGlobal = prioridade;
            descricaoEmergenciaGlobal = DescricaoEmergencia;
            outrasConsideracoesGlobal = OutrasConsideracoes;

            lblassetSN.Text = ativo.AtivoNS;
            lblName.Text = ativo.NomeAtivo;

            var departamentoLocalizacao = ctx.DepartamentoLocalizacao.Where(DepartamentoLocalizacao => DepartamentoLocalizacao.ID == ativo.DepartamentoLocalizacaoId).FirstOrDefault();
            var departamento = ctx.Departamentos.Where(Departamento => Departamento.ID == departamentoLocalizacao.DepartamentoId).FirstOrDefault();

            lblDepartament.Text = departamento.Nome;
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void EMDetails_Load(object sender, EventArgs e)
        {
            dataViewList.Columns.Add("Part Name", "Part Name");
            dataViewList.Columns.Add("Amount", "Amount");
            dataViewList.Columns.Add("Action", "Action");


            dataViewList.ReadOnly = true;
            dataViewList.AllowUserToAddRows = false;
            dataViewList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataViewList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LoadData();
        }

        private void LoadData()
        {
            var ativos = ctx.Ativos.Where(b => b.EmpregadoId == Dados.UserLogado.ID).ToList();
            foreach (var ativo in ativos)
            {
                var manutencao = ctx.ManutencoesEmergencia.Where(b => b.AtivoId == ativo.ID).FirstOrDefault();
                var pecaAlterada = ctx.PecasAlteradas.Where(b => b.ManuntecaoEmergenciaId == manutencao.ID).ToList();
                var idPecaSelecionada = pecaAlterada[0].PecaId;
                var peca = ctx.Pecas.FirstOrDefault(p => p.ID == idPecaSelecionada);
                var nomePeca = peca.Nome;
                var quantidade = pecaAlterada[0].Quantidade;
                var action = "Remove";

                var linhaAdd = dataViewList.Rows.Add(nomePeca, quantidade, action);
            }

            var pecas = ctx.Pecas.Select(p => new { p.ID, p.Nome }).ToList();
            cbxPart.DisplayMember = "Nome";
            cbxPart.ValueMember = "ID";
            cbxPart.DataSource = pecas;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAddList_Click(object sender, EventArgs e)
        {
            long idSelecionado;
            var sel = cbxPart.SelectedValue;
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
                "Por favor, selecione um nome válido.".alert();
                return;
            }

            var peca = ctx.Pecas.Where(p => p.ID == idSelecionado).FirstOrDefault();
            var nomePeca = peca.Nome;
            var quantidade = txtAmount.Text;
            var action = "";

            var linhaAdd = dataViewList.Rows.Add(nomePeca, quantidade, action);
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var start = dateStart.Value;
            var complet = dateComplet.Value;
            var note = txtNote.Text;
            if (start > complet)
            {
                "A data de início não pode ser posterior à data de conclusão.".alert();
                return;
            }
            if (string.IsNullOrWhiteSpace(note))
            {
                "Por favor, insira uma nota para a manutenção.".alert();
                return;
            }

            long idSelecionado;
            var sel = cbxPart.SelectedValue;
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
                "Por favor, selecione um nome válido.".alert();
                return;
            }

            //var manutencaoid = ctx.ManutencoesEmergencia.FirstOrDefault(m => m.ID == 1);
            var idpeca = ctx.Pecas.Where(p => p.ID == idSelecionado).FirstOrDefault();
            var amount = txtAmount.Text;
            var manutencao = new ManutencoesEmergencia();
            manutencao.AtivoId = idAtivoGlobal;
            manutencao.PrioridadeId = prioridadeGlobal;
            manutencao.DescricaoEmergencia = descricaoEmergenciaGlobal;
            manutencao.OutrasConsideracoes = outrasConsideracoesGlobal;
            manutencao.MEDataInicio = start;
            manutencao.MEDataTermino = complet;
            manutencao.MENotaTecnica = note;
            ctx.ManutencoesEmergencia.Add(manutencao);
            ctx.SaveChanges();
            var pecaAlterada = new PecasAlteradas();
            pecaAlterada.PecaId = idpeca.ID;
            pecaAlterada.Quantidade = Convert.ToDecimal(amount);
            pecaAlterada.ManuntecaoEmergenciaId = manutencao.ID;
            ctx.PecasAlteradas.Add(pecaAlterada);
            ctx.SaveChanges();
        }
    }
}
