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
    public partial class EMRequestForm : Form
    {
        public EMRequestForm()
        {
            InitializeComponent();
        }

        public EMRequestForm(Ativos ativo) {
            InitializeComponent();
            ativo.NomeAtivo.alert();
        }
    }
}
