using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ishop
{
    public partial class FrmTrabajadores : Form
    {
        private const string CadenaConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\3AP-02\Documents\iShop.accdb";

        private int idTrabajadorActual = -1;
        private string rutaFotoActual = "";

        public FrmTrabajadores()
        {
            InitializeComponent();
        }

        private void FrmTrabajadores_Load(object sender, EventArgs e)
        {
            dgvTrabajadores.ReadOnly = true;
            dgvTrabajadores.AllowUserToAddRows = false;
            dgvTrabajadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrabajadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarTrabajadores();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarTrabajadores();
            MessageBox.Show("Directorio actualizado.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void CargarTrabajadores()
        {
            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    string sql = "SELECT Nombre, Nombre, Apellido, Telefono, CorreoElectronico, Rol FROM Trabajadores";
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(sql, cn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvTrabajadores.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar trabajadores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
