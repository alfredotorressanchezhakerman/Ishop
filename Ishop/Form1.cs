using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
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
        private const string CadenaConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\3AP-02\Documents\iShop.accdb";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmInicioCliente inicioCliente = new FrmInicioCliente();
            inicioCliente.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarProductosEnTarjetas();
        }

        private void CargarProductosEnTarjetas()
        {
            try
            {
                panel5.Controls.Clear();

                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    string sql = "SELECT Id, Producto, Precio, Foto FROM Productos ORDER BY Id";

                    using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                    {
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["Id"]);
                                string nombre = reader["Producto"].ToString();
                                decimal precio = Convert.ToDecimal(reader["Precio"]);
                                string rutaFoto = reader["Foto"].ToString();

                                // Crear instancia de tarjeta
                                TargetaProducto tarjeta = new TargetaProducto();

                                // Cargar imagen
                                Image foto = null;
                                if (!string.IsNullOrEmpty(rutaFoto) && File.Exists(rutaFoto))
                                {
                                    foto = Image.FromFile(rutaFoto);
                                }

                                // Completar los datos de la tarjeta
                                tarjeta.CargarDatos(id, nombre, precio, foto);

                                // Agregar la tarjeta al panel
                                panel5.Controls.Add(tarjeta);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlInicio_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {

        }

        private void btnTrabajadores_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmTrabajadores trabajadores = new FrmTrabajadores();
            trabajadores.Show();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            this.Hide();
            Productos productos = new Productos();
            productos.Show();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmHistorialVentas historialVentas = new FrmHistorialVentas();
            historialVentas.Show();
        }

        private void btnCarrito_Click(object sender, EventArgs e)
        {
            FrmCarrito carrito = new FrmCarrito();
            carrito.Show();
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
