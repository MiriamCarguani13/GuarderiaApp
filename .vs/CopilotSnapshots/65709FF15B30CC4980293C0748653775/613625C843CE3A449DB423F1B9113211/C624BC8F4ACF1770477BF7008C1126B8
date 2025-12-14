using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace GuarderiaApp
{
    public partial class FrmAsistencia : Form
    {
        public FrmAsistencia()
        {
            InitializeComponent();
            this.btnRegistrar.Click += btnRegistrar_Click;
            this.btnCargarAsistencias.Click += btnCargarAsistencias_Click;
        }

        private void FrmAsistencia_Load(object sender, EventArgs e)
        {
            CargarNinos();
            CargarMenus();
            CargarAsistencias();
        }

        private void CargarNinos()
        {
            string query = "SELECT ID_Matricula, Nombre FROM NINO";
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, null);
            cmbNino.DisplayMember = "Nombre";
            cmbNino.ValueMember = "ID_Matricula";
            cmbNino.DataSource = dt;
        }

        private void CargarMenus()
        {
            string query = "SELECT ID_Menu, Descripcion FROM Menu";
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, null);
            cmbMenu.DisplayMember = "Descripcion";
            cmbMenu.ValueMember = "ID_Menu";
            cmbMenu.DataSource = dt;
        }

        private void CargarAsistencias()
        {
            string query = "SELECT a.ID_Matricula, n.Nombre, a.Fecha, a.Asistencia, a.Observaciones " +
                           "FROM Asistencia_nino a " +
                           "JOIN NINO n ON a.ID_Matricula = n.ID_Matricula";
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, null);
            dgvAsistencias.DataSource = dt;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbNino.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un niño.");
                    return;
                }

                int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
                DateTime fecha = dtpFecha.Value.Date;

                // Validación: no admitir fechas futuras
                if (fecha > DateTime.Today)
                {
                    MessageBox.Show("No puede registrar asistencia para una fecha futura.");
                    return;
                }

                // Validación: no permitir más de una asistencia por día para el mismo niño
                string checkQuery = "SELECT COUNT(1) AS cnt FROM Asistencia_nino WHERE ID_Matricula = @id AND Fecha = @fecha";
                MySqlParameter[] checkParams = new MySqlParameter[]
                {
                    new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula },
                    new MySqlParameter("@fecha", MySqlDbType.Date) { Value = fecha }
                };

                DataTable dtCheck = ConexionBD.ObtenerDatosSQL(checkQuery, checkParams);
                int existing = 0;
                if (dtCheck != null && dtCheck.Rows.Count > 0)
                    existing = Convert.ToInt32(dtCheck.Rows[0]["cnt"]);

                if (existing > 0)
                {
                    MessageBox.Show("Ya existe una asistencia registrada para este niño en la fecha seleccionada.");
                    return;
                }

                string observaciones = txtObservaciones.Text.Trim().Replace("'", "''");
                string asistencia = rbPresente.Checked ? "Presente" : "Ausente";

                string queryAsistencia = "INSERT INTO Asistencia_nino (ID_Matricula, Fecha, Asistencia, Observaciones) " +
                                          "VALUES (@id, @fecha, @asis, @obs)";

                MySqlParameter[] parametros = new MySqlParameter[]
                {
                    new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula },
                    new MySqlParameter("@fecha", MySqlDbType.Date) { Value = fecha },
                    new MySqlParameter("@asis", MySqlDbType.VarChar) { Value = asistencia },
                    new MySqlParameter("@obs", MySqlDbType.VarChar) { Value = observaciones }
                };

                ConexionBD.EjecutarSQL(queryAsistencia, parametros);

                if (asistencia == "Presente")
                {
                    if (cmbMenu.SelectedValue != null)
                    {
                        int idMenu = Convert.ToInt32(cmbMenu.SelectedValue);
                        decimal costoComida = 0; // placeholder; if menu table has price, consider fetching it

                        string queryConsumo = "INSERT INTO Consumo_Menu (ID_Matricula, ID_Menu, Fecha, Costo_Comida) " +
                                               "VALUES (@id, @idmenu, @fecha, @costo)";

                        MySqlParameter[] parametrosConsumo = new MySqlParameter[]
                        {
                            new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula },
                            new MySqlParameter("@idmenu", MySqlDbType.Int32) { Value = idMenu },
                            new MySqlParameter("@fecha", MySqlDbType.Date) { Value = fecha },
                            new MySqlParameter("@costo", MySqlDbType.Decimal) { Value = costoComida }
                        };

                        ConexionBD.EjecutarSQL(queryConsumo, parametrosConsumo);
                    }
                }

                MessageBox.Show("Asistencia registrada correctamente.");
                CargarAsistencias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar asistencia: " + ex.Message);
            }
        }

        private void btnCargarAsistencias_Click(object sender, EventArgs e)
        {
            CargarAsistencias();
        }

        private void dgvAsistencias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCargarAsistencias_Click_1(object sender, EventArgs e)
        {

        }
    }
}
