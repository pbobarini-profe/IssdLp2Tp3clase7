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
        public List<DetallePedidos> detalles = new List<DetallePedidos>();
        public List<DtoDetallePedidos> dtoDetalles = new List<DtoDetallePedidos>();
        public PDetallePedidos(Pedidos pedidoSeleccionado)
        {
            InitializeComponent();
            pedido = pedidoSeleccionado;
        }

        private void PDetallePedidos_Load(object sender, EventArgs e)
        {
            detalles = NDetallePedidos.GetById(pedido);
            dtoDetalles = NDetallePedidos.GetDto(pedido);
            dtoDetallePedidosBindingSource.DataSource = dtoDetalles;
            platoBindingSource.DataSource = NPlato.Get();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                if(tbMonto.Text != "" && tbCantidad.Text != "")
                {
                    Plato plato = (Plato)comboBox1.SelectedItem;
                    int cantidad = int.Parse(tbCantidad.Text);
                    decimal monto = decimal.Parse(tbMonto.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
                    DetallePedidos dp = new DetallePedidos
                    {
                        Id = Guid.NewGuid(),
                        Pedidos = pedido,
                        Plato = plato,
                        Cantidad = cantidad,
                        Monto = monto
                    };
                    NDetallePedidos.Create(dp);
                    detalles.Add(dp);

                    MessageBox.Show("Registro agregado", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    throw new Exception("No puede tener campos vacios.");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Plato plato = (Plato)comboBox1.SelectedItem;
            if (plato != null && tbCantidad.Text != "") {
                int cantidad = int.Parse(tbCantidad.Text);
                tbMonto.Text = (plato.Precio * cantidad).ToString();

            }
        }

        private void tbCantidad_TextChanged(object sender, EventArgs e)
        {
            Plato plato = (Plato)comboBox1.SelectedItem;
            if (plato != null && tbCantidad.Text != "")
            {
                int cantidad = int.Parse(tbCantidad.Text);
                tbMonto.Text = (plato.Precio * cantidad).ToString();

            }
        }
    }
}
