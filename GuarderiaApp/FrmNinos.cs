using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace GuarderiaApp
{
    public partial class FrmNinos : Form
    {
        public FrmNinos()
        {
            InitializeComponent();
            // Asociar eventos de botones
            this.btnGuardar.Click += btnGuardar_Click;
            this.btnModificar.Click += btnModificar_Click;
            this.btnEliminar.Click += btnEliminar_Click;
            this.btnBuscar.Click += btnBuscar_Click;
            this.dgvNinos.SelectionChanged += dgvNinos_SelectionChanged;
        }

        private void FrmNinos_Load(object sender, EventArgs e)
        {
            CargarNinos();
        }

        private void CargarNinos()
        {
            string query = "SELECT * FROM NINO";
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, null);
            this.dgvNinos.DataSource = dt;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                DateTime fechaNacimiento = dtpFechaNacimiento.Value.Date;
                DateTime fechaIngreso = dtpFechaIngreso.Value.Date;
                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("Ingrese el nombre del niño.");
                    return;
                }

                if (!int.TryParse(txtCostoFijo.Text.Trim(), out int costoFijo))
                {
                    MessageBox.Show("Ingrese un valor numérico para el costo fijo.");
                    return;
                }

                string query = "INSERT INTO NINO (Nombre, Fecha_Nacimiento, Fecha_Ingreso, Costo_Fijo_Mensual) " +
                               "VALUES (@nombre, @fechaNac, @fechaIng, @costo)";

                MySqlParameter[] parametros = new MySqlParameter[]
                {
                    new MySqlParameter("@nombre", MySqlDbType.VarChar) { Value = nombre },
                    new MySqlParameter("@fechaNac", MySqlDbType.Date) { Value = fechaNacimiento },
                    new MySqlParameter("@fechaIng", MySqlDbType.Date) { Value = fechaIngreso },
                    new MySqlParameter("@costo", MySqlDbType.Int32) { Value = costoFijo }
                };

                ConexionBD.EjecutarSQL(query, parametros);
                MessageBox.Show("Niño registrado correctamente.");
                CargarNinos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(GetOrCreateIdField().Text ?? "", out int idMatricula))
                {
                    MessageBox.Show("Seleccione un niño para modificar.");
                    return;
                }

                string nombre = txtNombre.Text.Trim();
                DateTime fechaNacimiento = dtpFechaNacimiento.Value.Date;
                DateTime fechaIngreso = dtpFechaIngreso.Value.Date;
                if (!int.TryParse(txtCostoFijo.Text.Trim(), out int costoFijo))
                {
                    MessageBox.Show("Ingrese un valor numérico para el costo fijo.");
                    return;
                }

                string query = "UPDATE NINO SET Nombre = @nombre, Fecha_Nacimiento = @fechaNac, Fecha_Ingreso = @fechaIng, Costo_Fijo_Mensual = @costo WHERE ID_Matricula = @id";

                MySqlParameter[] parametros = new MySqlParameter[]
                {
                    new MySqlParameter("@nombre", MySqlDbType.VarChar) { Value = nombre },
                    new MySqlParameter("@fechaNac", MySqlDbType.Date) { Value = fechaNacimiento },
                    new MySqlParameter("@fechaIng", MySqlDbType.Date) { Value = fechaIngreso },
                    new MySqlParameter("@costo", MySqlDbType.Int32) { Value = costoFijo },
                    new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula }
                };

                ConexionBD.EjecutarSQL(query, parametros);
                MessageBox.Show("Datos del niño actualizados.");
                CargarNinos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(GetOrCreateIdField().Text ?? "", out int idMatricula))
                {
                    MessageBox.Show("Seleccione un niño para eliminar.");
                    return;
                }

                var confirm = MessageBox.Show("¿Confirma eliminar al niño seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes)
                    return;

                string query = "DELETE FROM NINO WHERE ID_Matricula = @id";
                MySqlParameter[] parametros = new MySqlParameter[]
                {
                    new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula }
                };

                ConexionBD.EjecutarSQL(query, parametros);
                MessageBox.Show("Niño eliminado.");
                CargarNinos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = string.Empty;
                // If there is a search box use it, otherwise use txtNombre
                var buscarControl = this.Controls.Find("txtBuscarNombre", true);
                if (buscarControl.Length > 0 && buscarControl[0] is TextBox tb)
                    nombre = tb.Text.Trim();
                else
                    nombre = txtNombre.Text.Trim();

                string query = "SELECT * FROM NINO WHERE Nombre LIKE @nombre";
                MySqlParameter[] parametros = new MySqlParameter[]
                {
                    new MySqlParameter("@nombre", MySqlDbType.VarChar) { Value = "%" + nombre + "%" }
                };

                DataTable dt = ConexionBD.ObtenerDatosSQL(query, parametros);
                this.dgvNinos.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void dgvNinos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNinos.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvNinos.SelectedRows[0];

            if (dgvNinos.Columns.Contains("ID_Matricula"))
            {
                var cellVal = row.Cells["ID_Matricula"].Value;
                GetOrCreateIdField().Text = cellVal?.ToString() ?? string.Empty;
            }
            else if (row.Cells.Count > 0)
            {
                GetOrCreateIdField().Text = row.Cells[0].Value?.ToString() ?? string.Empty;
            }

            // Map other fields if available
            if (dgvNinos.Columns.Contains("Nombre"))
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? string.Empty;

            if (dgvNinos.Columns.Contains("Fecha_Nacimiento"))
            {
                var val = row.Cells["Fecha_Nacimiento"].Value?.ToString();
                if (DateTime.TryParse(val, out DateTime dt))
                    dtpFechaNacimiento.Value = dt;
            }

            if (dgvNinos.Columns.Contains("Fecha_Ingreso"))
            {
                var val = row.Cells["Fecha_Ingreso"].Value?.ToString();
                if (DateTime.TryParse(val, out DateTime dt))
                    dtpFechaIngreso.Value = dt;
            }

            if (dgvNinos.Columns.Contains("Costo_Fijo_Mensual"))
                txtCostoFijo.Text = row.Cells["Costo_Fijo_Mensual"].Value?.ToString() ?? string.Empty;
        }

        private TextBox GetOrCreateIdField()
        {
            var txts = this.grpDatos.Controls.Find("txtIdMatricula", true);
            if (txts.Length > 0 && txts[0] is TextBox existing)
                return existing;

            var txtId = new TextBox() { Name = "txtIdMatricula", Visible = false };
            this.grpDatos.Controls.Add(txtId);
            return txtId;
        }

        private void LimpiarCampos()
        {
            txtNombre.Text = string.Empty;
            txtCostoFijo.Text = string.Empty;
            dtpFechaNacimiento.Value = DateTime.Today;
            dtpFechaIngreso.Value = DateTime.Today;
            var idField = GetOrCreateIdField();
            idField.Text = string.Empty;
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
