using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ishop
{
    public partial class FrmHistorialVentas : Form
    {
        private const string CadenaConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\3AP-02\Documents\iShop.accdb";
        public FrmHistorialVentas()
        {
            InitializeComponent();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmHistorialVentas_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;

            cmbMetodoDePago.Items.Clear();
            cmbMetodoDePago.Items.AddRange(new object[] { "Todos", "Efectivo", "Tarjeta", "Transferencia" });
            cmbMetodoDePago.SelectedIndex = 0;

            dgvHistorial.ReadOnly = true;
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarResumenHoy();
            BuscarVentas();
        }

        private void CargarResumenHoy()
        {
            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    DateTime inicioHoy = DateTime.Today;
                    DateTime finHoy = DateTime.Today.AddDays(1);

                    string sql = "SELECT COUNT(*), IIF(SUM(Total) IS NULL, 0, SUM(Total)) FROM Ventas WHERE FechaVenta >= ? AND FechaVenta < ?";
                    using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Date).Value = inicioHoy;
                        cmd.Parameters.Add("?", OleDbType.Date).Value = finHoy;

                        using (OleDbDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int tickets = Convert.ToInt32(dr[0]);
                                decimal totalDia = Convert.ToDecimal(dr[1]);
                                decimal promedio = tickets > 0 ? totalDia / tickets : 0m;

                                lblVentasDia.Text = $"$ {totalDia:0.00}";
                                lblTicketsEmitidos.Text = tickets.ToString();
                                lblTicketPromedio.Text = $"$ {promedio:0.00}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar resumen del día: " + ex.Message + " ⚠️", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarVentas();
        }

        private void BuscarVentas()
        {
            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();

                    DateTime desde = dtpDesde.Value.Date;
                    DateTime hasta = dtpHasta.Value.Date.AddDays(1);
                    string metodo = cmbMetodoDePago.SelectedItem?.ToString() ?? "Todos";

                    string sql = "SELECT * FROM Ventas WHERE FechaVenta >= ? AND FechaVenta < ?";
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = cn;
                    cmd.Parameters.Add("?", OleDbType.Date).Value = desde;
                    cmd.Parameters.Add("?", OleDbType.Date).Value = hasta;

                    if (metodo != "Todos")
                    {
                        sql += " AND MetodoPago = ?";
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = metodo;
                    }

                    sql += " ORDER BY FechaVenta DESC";
                    cmd.CommandText = sql;

                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvHistorial.DataSource = dt;
                    LimpiarDetalle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar ventas: " + ex.Message + " Nop ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHistorial_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvHistorial.CurrentRow == null || dgvHistorial.CurrentRow.IsNewRow) return;

            DataRowView fila = dgvHistorial.CurrentRow.DataBoundItem as DataRowView;
            if (fila == null) return;

            string folio = fila.Row.Table.Columns.Contains("Folio") ? fila["Folio"].ToString() : fila["Id"].ToString();
            string cliente = fila.Row.Table.Columns.Contains("Cliente") ? fila["Cliente"].ToString() : "Público en general";
            string detalle = fila.Row.Table.Columns.Contains("Detalle") ? fila["Detalle"].ToString() : "Sin detalle de artículos";

            decimal subtotal = fila.Row.Table.Columns.Contains("Subtotal") && fila["Subtotal"] != DBNull.Value ? Convert.ToDecimal(fila["Subtotal"]) : 0m;
            decimal iva = fila.Row.Table.Columns.Contains("IVA") && fila["IVA"] != DBNull.Value ? Convert.ToDecimal(fila["IVA"]) : 0m;
            decimal total = fila.Row.Table.Columns.Contains("Total") && fila["Total"] != DBNull.Value ? Convert.ToDecimal(fila["Total"]) : 0m;

            lblFolio.Text = "Folio: " + folio;
            lblCliente.Text = "Cliente: " + cliente;
            //rtbDetalleItems.Text = detalle;
            lblSubtotal.Text = $"$ {subtotal:0.00}";
            lblImpuestos.Text = $"$ {iva:0.00}";
            lblTOTAL.Text = $"$ {total:0.00}";
        }

        private void LimpiarDetalle()
        {
            lblFolio.Text = "Folio: #";
            lblCliente.Text = "Cliente: *";
            //rtbDetalleItems.Clear();
            lblSubtotal.Text = "$ 0.00";
            lblImpuestos.Text = "$ 0.00";
            lblTOTAL.Text = "$ 0.00";
        }

        private void btnEliminarTicket_Click(object sender, EventArgs e)
        {
            EliminarVentaSeleccionada("¿Seguro que deseas eliminar este ticket del historial?");
        }

        private void btnCancelarVenta_Click(object sender, EventArgs e)
        {
            EliminarVentaSeleccionada("¿Seguro que deseas cancelar esta venta?");
        }

        private void EliminarVentaSeleccionada(string mensajeConfirmacion)
        {
            if (dgvHistorial.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una venta de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(mensajeConfirmacion, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int idVenta = Convert.ToInt32(dgvHistorial.CurrentRow.Cells["Id"].Value);

                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    string sql = "DELETE FROM Ventas WHERE Id = ?";
                    using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("?", idVenta);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Registro actualizado correctamente.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarResumenHoy();
                BuscarVentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar/cancelar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (dgvHistorial.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una venta para imprimir su ticket.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string textoTicket = $"{lblFolio.Text}\n{lblCliente.Text}\n" +
                                 "-------------------------\n" +
                                 //$"{rtbDetalleItems.Text}\n" +
                                 "-------------------------\n" +
                                 $"Subtotal: {lblSubtotal.Text}\n" +
                                 $"Impuestos: {lblImpuestos.Text}\n" +
                                 $"TOTAL PAGO: {lblTOTAL.Text}";

            PrintDocument doc = new PrintDocument();
            doc.PrintPage += (s, ev) =>
            {
                ev.Graphics.DrawString(textoTicket, new Font("Consolas", 10), Brushes.Black, new PointF(20, 20));
            };

            using (PrintPreviewDialog preview = new PrintPreviewDialog { Document = doc })
            {
                preview.ShowDialog();
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }
    }
}
