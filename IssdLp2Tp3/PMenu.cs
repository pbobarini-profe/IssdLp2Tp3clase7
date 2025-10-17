using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IssdLp2Tp3
{
    public partial class PMenu : Form
    {
        public PMenu()
        {
            InitializeComponent();
        }

        private void platosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PPlatos pPlatos = new PPlatos();
            pPlatos.Show();
        }

        private void PMenu_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla '_TP2_LP1_202402DataSet.Platos' Puede moverla o quitarla según sea necesario.
            this.platosTableAdapter.Fill(this._TP2_LP1_202402DataSet.Platos);

        }

        private void pedidosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PPedidos pedidos = new PPedidos();
            pedidos.Show();
        }
    }
}
