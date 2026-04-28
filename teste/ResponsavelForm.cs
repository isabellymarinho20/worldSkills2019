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
using System.Data.Entity;

namespace teste
{
    public partial class ResponsavelForm : Form
    {
        public ResponsavelForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void ResponsavelForm_Load(object sender, EventArgs e)
        {
            dataViewAssets.Columns.Add("AssetSN", "Asset SN");
            dataViewAssets.Columns.Add("AssetName", "Asset Name");
            dataViewAssets.Columns.Add("LastClosedEM", "Last Closed EM");
            dataViewAssets.Columns.Add("NumberEMs", "Number of EMs");

            dataViewAssets.ReadOnly = true;
            dataViewAssets.AllowUserToAddRows = false;
            dataViewAssets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataViewAssets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
     
            LoadData();
        }

        MUNDIAL2Entities ctx = new MUNDIAL2Entities();
        private void LoadData()
        {
            var ativos = ctx.Ativos.Where(b => b.EmpregadoId == Dados.UserLogado.ID).ToList();
            foreach (var ativo in ativos) {
                //var numberEms = ctx.ManutencoesEmergencia.Where(b => b.AtivoId == ativo.ID).Count(); ou 
                var numberEms = ativo.ManutencoesEmergencia.Count(); // aqui ja gera uma lista
                var UltimaManutencao = ativo.ManutencoesEmergencia.Where(b => b.MEDataTermino != null).OrderBy(b => b.MEDataTermino).LastOrDefault();
                var dataUltimaManutencao = UltimaManutencao == null ? "--":  UltimaManutencao.MEDataTermino.Value.ToString("yyyy-mm-dd");

                var ManutencaoAberta = ativo.ManutencoesEmergencia.Where(b => b.MEDataTermino == null).Any();

                var linhaAdd = dataViewAssets.Rows.Add(ativo.AtivoNS, ativo.NomeAtivo, dataUltimaManutencao, numberEms);

                if (ManutencaoAberta) {
                    dataViewAssets.Rows[linhaAdd].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#088074");
                }
            }
        }

        private void btnSendEmergency_Click(object sender, EventArgs e)
        {
            if(dataViewAssets.SelectedRows.Count != 1)
            {
                "Selecione 1 ativo!".alert();
                return;
            }
            
            var assetSNSelecionado = dataViewAssets.SelectedRows[0].Cells[0].Value.ToString();
            var ativoSelecionado = ctx.Ativos.FirstOrDefault(b => b.AtivoNS == assetSNSelecionado);
            this.Hide();
            new EMRequestForm(ativoSelecionado).Show();

        }
    }
}
