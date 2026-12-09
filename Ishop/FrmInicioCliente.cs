using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ishop
{
    public partial class FrmInicioCliente : Form
    {
        private const string CadenaConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\3AP-02\Documents\iShop.accdb";
        OleDbConnection connection = new OleDbConnection(CadenaConexion);
        private string _rutaFotoSeleccionada = "";
        private int _idTrabajadorActual = 0;
        public FrmInicioCliente()
        {
            InitializeComponent();
        }

        private void FrmInicioCliente_Load(object sender, EventArgs e)
        {
            if (pctPerfil != null)
            {
                pctPerfil.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnSeleccionarFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar foto de perfil";
                ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _rutaFotoSeleccionada = ofd.FileName;
                    pctPerfil.Image = Image.FromFile(_rutaFotoSeleccionada);
                }
            }
        }

        private void btnLimpiarCampos_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            _idTrabajadorActual = 0;
            _rutaFotoSeleccionada = "";

            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtRol.Clear();
            txtContraseña.Clear();

            if (pctPerfil != null)
                pctPerfil.Image = null;

            txtNombre.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            OleDbCommand cmd = connection.CreateCommand();
            connection.Open();
            cmd.CommandText = "INSERT INTO Trabajadores(Nombre, Apellido ,Telefono, CorreoElectronico, Rol, Contraseña, Foto)VALUES('" + txtNombre.Text + "', '" + txtApellido.Text + "', '" + txtTelefono.Text + "', '" + txtCorreo.Text + "', '" + txtRol.Text + "', '" + txtContraseña.Text + "', '" + txtFoto.Text + "' )";
            cmd.Connection = connection;
            cmd.ExecuteNonQuery();
            MessageBox.Show("Registro del Trabajador almacenado");
            connection.Close();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string criterioNombre = txtNombre.Text.Trim();
            string criterioCorreo = txtCorreo.Text.Trim();

            if (string.IsNullOrWhiteSpace(criterioNombre) && string.IsNullOrWhiteSpace(criterioCorreo))
            {
                MessageBox.Show("Escribe un Nombre o Correo para buscar. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string consulta = "SELECT * FROM Trabajadores WHERE CorreoElectronico = ?";
            connection.Open();

            try
            {
                OleDbCommand cmd = new OleDbCommand(consulta, connection);
                cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);

                OleDbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    txtNombre.Text = reader["Nombre"].ToString();
                    txtApellido.Text = reader["Apellido"].ToString();
                    txtTelefono.Text = reader["Telefono"].ToString();
                    txtCorreo.Text = reader["CorreoElectronico"].ToString();
                    txtRol.Text = reader["Rol"].ToString();
                    txtContraseña.Text = reader["Contraseña"].ToString();
                    txtFoto.Text = reader["Telefono"].ToString();
                    pctPerfil.ImageLocation = reader["Foto"].ToString();
                }
                else
                {
                    MessageBox.Show("No se encontró ningún registro con ese número de cuenta.");
                    LimpiarCampos();
                }

            }
            catch (OleDbException ex)
            {

                MessageBox.Show("Error al buscar el registro: " + ex.Message);
            }
            connection.Close();
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idTrabajadorActual <= 0)
            {
                MessageBox.Show("Primero busca un trabajador para cargarlo y poder eliminarlo. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resp = MessageBox.Show($"¿Seguro que deseas eliminar a {txtNombre.Text} {txtApellido.Text}? ", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp != DialogResult.Yes) return;

            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    string sql = "DELETE FROM Trabajadores WHERE Nombre = ?";
                    using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = _idTrabajadorActual;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Trabajador eliminado correctamente. ", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar trabajador: " + ex.Message + "", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
