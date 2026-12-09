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
    public partial class FrmCarrito : Form
    {
        private const string CadenaConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\3AP-02\Documents\iShop.accdb";
        //"C:\Users\3AP-01\Documents\iShop.accdb"
        private const decimal TasaIva = 0.16m;

        private string _metodoPago = "Efectivo";
        private decimal _totalPagar = 0m;
        private string _ultimoTicketTexto = "";
        public FrmCarrito()
        {
            InitializeComponent();
        }

        private void FrmCarrito_Load(object sender, EventArgs e)
        {
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.ReadOnly = true;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (lblFolio != null)
                lblFolio.Text = "Folio #: " + DateTime.Now.ToString("yyyyMMdd-HHmmss");

            SeleccionarMetodoPago("Efectivo", btnEfectivo);
            ActualizarTotales();
        }

        private void SeleccionarMetodoPago(string metodo, Button activo)
        {
            _metodoPago = metodo;

            btnEfectivo.BackColor = SystemColors.Control;
            btnTarjeta.BackColor = SystemColors.Control;
            btnTransefencia.BackColor = SystemColors.Control;

            if (activo != null)
                activo.BackColor = Color.LightSkyBlue;

            if (_metodoPago != "Efectivo")
            {
                txtMontoReci.Text = _totalPagar.ToString("0.00");
                txtMontoReci.Enabled = false;
            }
            else
            {
                txtMontoReci.Enabled = true;
            }

            CalcularCambio();
        }

        private void btnEfectivo_Click(object sender, EventArgs e)
        {
            SeleccionarMetodoPago("Efectivo", btnEfectivo);
        }

        private void btnTarjeta_Click(object sender, EventArgs e)
        {
            SeleccionarMetodoPago("Tarjeta", btnTarjeta);
        }

        private void btnTransefencia_Click(object sender, EventArgs e)
        {
            SeleccionarMetodoPago("Transferencia", btnTransefencia);
        }

        private void ActualizarTotales()
        {
            int totalArticulos = 0;
            decimal suma = 0m;

            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                totalArticulos += Convert.ToInt32(row.Cells["colCantidad"].Value);
                suma += Convert.ToDecimal(row.Cells["colSubtotal"].Value);
            }

            _totalPagar = suma;
            decimal subTotal = _totalPagar / (1m + TasaIva);
            decimal iva = _totalPagar - subTotal;

            lblTotalDeArticulos.Text = $"Total de Artículos: {totalArticulos}";
            lblSubtotalCarrito.Text = $"SubTotal: ${subTotal:0.00}";
            lblIVACarrito.Text = $"IVA(16%): ${iva:0.00}";
            lblTotalCarrito.Text = $"$ {_totalPagar:0.00}";

            if (_metodoPago != "Efectivo")
            {
                txtMontoReci.Text = _totalPagar.ToString("0.00");
            }

            CalcularCambio();
        }

        private void CalcularCambio()
        {
            if (!decimal.TryParse(txtMontoReci.Text.Trim(), out decimal recibido))
            {
                txtCambio.Text = "$0.00";
                return;
            }

            decimal cambio = recibido - _totalPagar;
            txtCambio.Text = cambio >= 0 ? $"${cambio:0.00}" : "$0.00";
        }

        private void txtMontoReci_TextChanged(object sender, EventArgs e)
        {
            CalcularCambio();
        }

        private string ConstruirTextoTicket(string metodo, decimal recibido, decimal cambio)
        {
            string cliente = lblClientes != null && !string.IsNullOrWhiteSpace(lblClientes.Text) ? lblClientes.Text.Trim() : "Público en general";
            string folio = lblFolio != null ? lblFolio.Text : "Folio #";
            string fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            string texto = "=== iSHOP TICKET ===\n" +
                           $"{folio}\nFecha: {fecha}\nCliente: {cliente}\n" +
                           "------------------------------\n";

            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                string prod = row.Cells["colProducto"].Value.ToString();
                string cant = row.Cells["colCantidad"].Value.ToString();
                string sub = row.Cells["colSubtotal"].Value.ToString();
                texto += $"{cant}x {prod} - ${sub}\n";
            }

            texto += "------------------------------\n" +
                     $"{lblSubtotalCarrito.Text}\n{lblIVACarrito.Text}\nTOTAL: ${_totalPagar:0.00}\n" +
                     $"Pago: {metodo}\nRecibido: ${recibido:0.00}\nCambio: ${cambio:0.00}\n" +
                     "¡Gracias por su compra! ✨";

            return texto;
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_ultimoTicketTexto))
            {
                MessageBox.Show("Primero realiza el pago para generar el ticket.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PrintDocument doc = new PrintDocument();
            doc.PrintPage += (s, ev) =>
            {
                ev.Graphics.DrawString(_ultimoTicketTexto, new Font("Consolas", 10), Brushes.Black, new PointF(20, 20));
            };

            using (PrintPreviewDialog preview = new PrintPreviewDialog { Document = doc })
            {
                preview.ShowDialog();
            }
        }

        private void btnCancelarVenta_Click(object sender, EventArgs e)
        {
            var resp = MessageBox.Show("¿Deseas cancelar la venta actual y vaciar el carrito?", "Cancelar venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                LimpiarVenta();
            }
        }

        private void LimpiarVenta()
        {
            dgvCarrito.Rows.Clear();
            txtMontoReci.Clear();
            if (lblClientes != null) { lblClientes.Text = ""; }
            if (lblFolio != null) lblFolio.Text = "#: " + DateTime.Now.ToString("yyyyMMdd-HHmmss");

            _totalPagar = 0m;
            SeleccionarMetodoPago("Efectivo", btnEfectivo);
            ActualizarTotales();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
