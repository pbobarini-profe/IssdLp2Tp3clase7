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
    public partial class PPlatos : Form
    {
        List<Plato> platos = new List<Plato>();
        Plato platoSeleccionado = new Plato();
        public PPlatos()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if(tbDescripcion.Text != "" && tbPrecio.Text != "")
                {
                    string descripcion = tbDescripcion.Text;
                    decimal precio = decimal.Parse(tbPrecio.Text.Replace(",","."), System.Globalization.CultureInfo.InvariantCulture);
                    Plato p = new Plato { 
                        Id = Guid.NewGuid(),
                        Descripcion = descripcion,
                        Precio = precio
                    };
                    NPlato.Create(p);
                    platos.Add(p);
                    platoBindingSource.DataSource = null;
                    platoBindingSource.DataSource = platos;
                    MessageBox.Show("Registro agregado", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information );
                }
                else
                {
                    throw new Exception("No puede tener campos vacios.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
        }

        private void PPlatos_Load(object sender, EventArgs e)
        {
            platos = NPlato.Get();
            platoBindingSource.DataSource = platos;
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
                if (result == DialogResult.Yes) {
                    NPlato.Delete(platoSeleccionado.Id);
                    MessageBox.Show("Registro eliminado", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    platos.RemoveAll(p => p.Id == platoSeleccionado.Id);
                    platoBindingSource.DataSource = null;
                    platoBindingSource.DataSource = platos;
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            platoSeleccionado = (Plato)platoBindingSource.Current;
            if (platoSeleccionado != null) { 
                tbDescripcion.Text = platoSeleccionado.Descripcion;
                tbPrecio.Text = platoSeleccionado.Precio.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbDescripcion.Text != "" && tbPrecio.Text != "")
                {
                    string descripcion = tbDescripcion.Text;
                    decimal precio = decimal.Parse(tbPrecio.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
                    platoSeleccionado.Descripcion = descripcion;
                    platoSeleccionado.Precio = precio;
                    NPlato.Update(platoSeleccionado);
                    Plato plato = platos.Find(p => p.Id == platoSeleccionado.Id);
                    plato.Descripcion = platoSeleccionado.Descripcion;
                    plato.Precio = platoSeleccionado.Precio;
                    platoBindingSource.DataSource = null;
                    platoBindingSource.DataSource = platos;
                    MessageBox.Show("Registro modificado", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void button4_Click(object sender, EventArgs e)
        {
            decimal min = tbMin.Text !=""? decimal.Parse(tbMin.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture):0;
            decimal max = tbMax.Text != "" ? decimal.Parse(tbMax.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture):999999;
            platoBindingSource.DataSource = null;
            platoBindingSource.DataSource = platos.Where(p => p.Precio >= min && p.Precio <= max);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            platoBindingSource.DataSource = null;
            platoBindingSource.DataSource = platos;
        }
    }
}
