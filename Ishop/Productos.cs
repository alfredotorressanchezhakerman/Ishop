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
    public partial class Productos : Form
    {
        public Productos()
        {
            InitializeComponent();
        }
        private const string CadenaConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\3AP-02\Documents\iShop.accdb";

        private int idProductoActual = -1;
        private string rutaImagenActual = "";

        private void CargarCategorias()
        {
            cmbCategoria.Items.Clear();

            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    string sql = "SELECT DISTINCT Categoria FROM Productos ORDER BY Categoria";
                    using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                    {
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbCategoria.Items.Add(reader["Categoria"].ToString());
                            }
                        }
                    }
                }
            }
            catch
            {
                // Si falla, usar categorías de prueba
                cmbCategoria.Items.AddRange(new object[] {
                    "PC",
                    "Telefonos",
                    "Audifonos",
                    "Fundas Telefonos",
                    "Tableta",
                    "Lampara de Mesa",
                    "Portatil",
                    "Teclado para Tableta",
                    "Mochila Para Portatil",
                    "Cargador Universal Ugreen",
                });
            }

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
        }
        private void CargarProductos()
        {
            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    string sql = "SELECT Id, Producto, Categoria, Precio, Stock, Foto FROM Productos ORDER BY Id";
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(sql, cn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvProductos.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== CUANDO SELECCIONA UN PRODUCTO EN EL DATAGRIDVIEW =====
        private void DgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

                idProductoActual = Convert.ToInt32(fila.Cells["Id"].Value);
                txtIDProducto.Text = idProductoActual.ToString();
                txtNombreProducto.Text = fila.Cells["Producto"].Value.ToString();
                cmbCategoria.SelectedItem = fila.Cells["Categoria"].Value.ToString();
                dupPrecio.Text = fila.Cells["Precio"].Value.ToString();
                dupStock.Text = fila.Cells["Stock"].Value.ToString();
                string rutaFoto = fila.Cells["Foto"].Value?.ToString();
                rutaImagenActual = rutaFoto;

                if (!string.IsNullOrEmpty(rutaFoto) && File.Exists(rutaFoto))
                {
                    pctProducto.ImageLocation = rutaFoto;
                }
                else
                {
                    pctProducto.Image = null;
                }

                CargarImagenProducto(idProductoActual);
            }
            else
            {
                MessageBox.Show("Selecciona un producto válido de la lista", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
        }

        // ===== VALIDAR CAMPOS =====
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text))
            {
                MessageBox.Show("El nombre del producto es requerido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbCategoria.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona una categoría", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(dupPrecio.Text, out decimal precio) || precio < 0)
            {
                MessageBox.Show("El precio debe ser un número válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(dupStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("El stock debe ser un número válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtIDProducto.Clear();
            txtNombreProducto.Clear();
            dupPrecio.Text = "0";
            dupStock.Text = "0";
            txtImagen.Clear();
            rutaImagenActual = "";
            pctProducto.Image = null;
            idProductoActual = -1;

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
        }

        private void CargarImagenProducto(int idProducto)
        {
            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    string sql = "SELECT Foto FROM Productos ORDER BY Id";

                    using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", idProducto);
                        object resultado = cmd.ExecuteScalar();

                        if (resultado != null && !string.IsNullOrEmpty(resultado.ToString()))
                        {
                            rutaImagenActual = resultado.ToString();
                            txtImagen.Text = Path.GetFileName(rutaImagenActual);

                            if (File.Exists(rutaImagenActual))
                            {
                                pctProducto.ImageLocation = rutaImagenActual;
                            }
                        }
                        else
                        {
                            pctProducto.Image = null;
                            txtImagen.Clear();
                            rutaImagenActual = "";
                        }
                    }
                }
            }
            catch
            {
                pctProducto.Image = null;
                txtImagen.Clear();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnImagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Selecciona una imagen";
                ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp|Todos los archivos|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    rutaImagenActual = txtImagen.Text;
                    txtImagen.Text = Path.GetFileName(rutaImagenActual);

                    try
                    {
                        pctProducto.ImageLocation = rutaImagenActual;
                    }
                    catch
                    {
                        MessageBox.Show("No se pudo cargar la imagen", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idProductoActual < 0)
            {
                MessageBox.Show("Selecciona un producto de la lista para eliminar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar este producto?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();
                    string sql = "DELETE FROM Productos WHERE Id = @id";

                    using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", idProductoActual);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Producto eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idProductoActual < 0)
            {
                MessageBox.Show("Selecciona un producto de la lista para actualizar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidarCampos())
                return;

            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();

                    string sql = "UPDATE Productos SET Producto = @nombre, Categoria = @categoria, " +
                               "Precio = @precio, Stock = @stock, Foto = @imagen WHERE Id = @id";

                    using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", txtNombreProducto.Text);
                        cmd.Parameters.AddWithValue("@categoria", cmbCategoria.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@precio", decimal.Parse(dupPrecio.Text));
                        cmd.Parameters.AddWithValue("@stock", int.Parse(dupStock.Text));
                        cmd.Parameters.AddWithValue("@imagen", rutaImagenActual);
                        cmd.Parameters.AddWithValue("@id", idProductoActual);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Producto actualizado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
                {
                    cn.Open();

                    // Si es nuevo producto (txtIDProducto vacío)
                    if (string.IsNullOrWhiteSpace(txtIDProducto.Text))
                    {
                        string sql = "INSERT INTO Productos (Producto, Stock, Categoria, Precio) " +
                                   "VALUES (@producto, @stock, @categoria, @precio)";

                        using (OleDbCommand cmd = new OleDbCommand(sql, cn))
                        {
                            cmd.Parameters.AddWithValue("@producto", txtNombreProducto.Text);
                            cmd.Parameters.AddWithValue("@categoria", cmbCategoria.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@precio", decimal.Parse(dupPrecio.Text));
                            cmd.Parameters.AddWithValue("@stock", int.Parse(dupStock.Text));
                            cmd.Parameters.AddWithValue("@imagen", rutaImagenActual);

                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Producto guardado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Para insertar nuevo producto, deja el ID vacío.\nHaz clic en 'Limpiar' primero.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Productos_Load(object sender, EventArgs e)
        {
            try
            {
                // Cargar categorías en el ComboBox
                CargarCategorias();

                // Cargar todos los productos en el DataGridView
                CargarProductos();

                // Configurar el DataGridView
                dgvProductos.ReadOnly = true;
                dgvProductos.AllowUserToAddRows = false;
                dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Evento para cuando selecciona una fila del DataGridView
                dgvProductos.CellClick += DgvProductos_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el formulario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //dupPrecio.Minimum = 0;
            //dupPrecio.Maximum = 1000000; 
            //dupPrecio.DecimalPlaces = 2; 
            //dupPrecio.Increment = 10; 

            //dupStock.Minimum = 0;
            //dupStock.Maximum = 100000;
            //dupStock.DecimalPlaces = 0; 
            //dupStock.Increment = 1;     
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void txtImagen_TextChanged(object sender, EventArgs e)
        {

        }
    }
}