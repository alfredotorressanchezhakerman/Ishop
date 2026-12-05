using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace Ishop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
         
        }

        private void btnCarrito_Click(object sender, EventArgs e)
        {

        }

        private void pnlInicio_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmInicioCliente Trabajadores = new FrmInicioCliente();
            Trabajadores.Show();
        }

        private void flowLayoutPanelProducto_Paint(object sender, PaintEventArgs e)
        {
            AutoScroll = true;
        }

        private void MostrarProductos(DataTable tablaProductos)
        {


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
