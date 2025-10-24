using Modelos;
using Negocio;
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
    public partial class PDetallePedidos : Form
    {
        public Pedidos pedido;
        public PDetallePedidos(Pedidos pedidoSeleccionado)
        {
            InitializeComponent();
            pedido = pedidoSeleccionado;
        }

        private void PDetallePedidos_Load(object sender, EventArgs e)
        {
            detallePedidosBindingSource.DataSource = NDetallePedidos.GetById(pedido);
            platoBindingSource.DataSource = NPlato.Get();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
