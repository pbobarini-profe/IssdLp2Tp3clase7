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
    public partial class PPedidos : Form
    {
        public PPedidos()
        {
            InitializeComponent();
        }
        List<Pedidos> pedidos = new List<Pedidos>();
        Pedidos pedidoSeleccionado = new Pedidos();

        private void PPedidos_Load(object sender, EventArgs e)
        {
            pedidos = NPedidos.Get();
            pedidosBindingSource.DataSource = pedidos;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbDescripcion.Text != "" && dateTimePicker1.Text != "")
                {
                    string descripcion = tbDescripcion.Text;
                    DateTime fecha = dateTimePicker1.Value;
                    Pedidos p = new Pedidos
                    {
                        Id = Guid.NewGuid(),
                        Descripcion = descripcion,
                        Fecha = fecha
                    };
                    NPedidos.Create(p);
                    pedidos.Add(p);
                    pedidosBindingSource.DataSource = null;
                    pedidosBindingSource.DataSource = pedidos;
                    MessageBox.Show("Registro agregado", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    throw new Exception("No puede tener campos vacios.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Desea borrar el registro?",
                    "Confirmacion Eliminar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                    );
                if (result == DialogResult.Yes)
                {
                    NPedidos.Delete(pedidoSeleccionado.Id);
                    MessageBox.Show("Registro eliminado", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    pedidos.RemoveAll(p => p.Id == pedidoSeleccionado.Id);
                    pedidosBindingSource.DataSource = null;
                    pedidosBindingSource.DataSource = pedidos;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            pedidoSeleccionado = (Pedidos)pedidosBindingSource.Current;
            if (pedidoSeleccionado != null)
            {
                tbDescripcion.Text = pedidoSeleccionado.Descripcion;
                dateTimePicker1.Text = pedidoSeleccionado.Fecha.ToString();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            PDetallePedidos pDetallePedidos = new PDetallePedidos(pedidoSeleccionado);
            pDetallePedidos.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            PPedidoReporte pPedidoReporte = new PPedidoReporte(pedidoSeleccionado);
            pPedidoReporte.Show();
        }
    }
}
