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
    public partial class TargetaProducto : UserControl
    {
        public int IdProducto { get; set; }
        public TargetaProducto()
        {
            InitializeComponent();
        }

        public void CargarDatos(int id, string nombre, decimal precio, Image foto)
        {
            IdProducto = id;
            lblNombre.Text = nombre;
            lblPrecio.Text = precio.ToString("C2");
            pcbProducto.Image = foto;
        }

        private void TargetaProducto_Load(object sender, EventArgs e)
        {
            CargarDatos(IdProducto, lblNombre.Text, decimal.Parse(lblPrecio.Text, System.Globalization.NumberStyles.Currency), pcbProducto.Image);
        }
    }
}
