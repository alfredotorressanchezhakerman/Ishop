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
            MostrarProductos();

        }

        private void btnCarrito_Click(object sender, EventArgs e)
        {

        }

        private void pnlInicio_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanelProducto_Paint(object sender, PaintEventArgs e)
        {
            AutoScroll = true;
        }

        private void MostrarProductos(DataTable tablaProductos)
        {
            flowLayoutPanelProducto.Controls.Clear();
            foreach (DataRow fila in tablaProductos.Rows)
            {
                int id = Convert.ToInt32(fila["IdProducto"]);
                string nombre = fila["Nombre"].ToString();
                decimal precio = Convert.ToDecimal(fila["Precio"]);
                Image foto = BytesAImage(fila["Imagen"] as byte[]);

                var targeta = new TargetaProducto();
                targeta.CargarDatos(id, nombre, precio, foto);
                targeta.Margin = new Padding(10);

                flowLayoutPanelProducto.Controls.Add(targeta);
            }
        }

        private Image BytesAImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            using (var ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);
            }
        }
    }
}
