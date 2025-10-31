using Microsoft.Reporting.WinForms;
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
    public partial class PPedidoReporte : Form
    {
        public Pedidos pedidoSeleccionado;
        public PPedidoReporte(Pedidos p)
        {
            InitializeComponent();
            pedidoSeleccionado = p;
        }

        private void PPedidoReporte_Load(object sender, EventArgs e)
        {

            List<DtoInforme> lista = new List<DtoInforme>();
            List<DetallePedidos> detalles = NDetallePedidos.GetById(pedidoSeleccionado);
            lista = detalles.Select(
                d => new DtoInforme
                {
                    Id = d.Id,
                    idPedido = d.Pedidos.Id,
                    FechaPedido = d.Pedidos.Fecha,
                    Cantidad = d.Cantidad,
                    NombrePlato = d.Plato.Descripcion,
                    PrecioUnitario = d.Plato.Precio,
                    Subtotal = d.Cantidad * d.Plato.Precio
                }).ToList();
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource(
                    "DataSet1",
                    lista
                )
            );
            reportViewer1.RefreshReport();
        }
    }
}
