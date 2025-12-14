using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace GuarderiaApp
{
    public partial class FrmServiciosAdicionales : Form
    {
        public FrmServiciosAdicionales()
        {
            InitializeComponent();
            this.btnRegistrarServicio.Click += btnRegistrarServicio_Click;
            this.btnConsultarServicios.Click += btnConsultarServicios_Click;
        }

        private void FrmServiciosAdicionales_Load(object sender, EventArgs e)
        {
            CargarNinos();
            CargarServicios();
            CargarServiciosPrestados();
        }

        private void CargarNinos()
        {
            string query = "SELECT ID_Matricula, Nombre FROM NINO";
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, null);
            cmbNino.DisplayMember = "Nombre";
            cmbNino.ValueMember = "ID_Matricula";
            cmbNino.DataSource = dt;
        }

        private void CargarServicios()
        {
            string query = "SELECT ID_Servicio_Ad, Nombre_Servicio, Tarifa_Base FROM Servicio_Adicional";
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, null);
            cmbServicio.DisplayMember = "Nombre_Servicio";
            cmbServicio.ValueMember = "ID_Servicio_Ad";
            cmbServicio.DataSource = dt;
        }

        private void CargarServiciosPrestados()
        {
            if (cmbNino.SelectedValue == null)
                return;

            int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
            string query = "SELECT sa.Nombre_Servicio, sap.Fecha, sap.Importe, sap.Observaciones " +
                           "FROM Serv_Ad_Pres sap " +
                           "JOIN Servicio_Adicional sa ON sap.ID_Servicio_Ad = sa.ID_Servicio_Ad " +
                           "WHERE sap.ID_Matricula = @id";

            MySqlParameter[] p = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula } };
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, p);
            dgvServicios.DataSource = dt;
        }

        private void btnRegistrarServicio_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbNino.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un niño.");
                    return;
                }
                if (cmbServicio.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un servicio.");
                    return;
                }

                int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
                int idServicio = Convert.ToInt32(cmbServicio.SelectedValue);
                DateTime fechaServicio = dtpFechaServicio.Value.Date;
                string observaciones = txtObservaciones.Text.Trim().Replace("'", "''");

                // Obtener tarifa del servicio
                string queryTarifa = "SELECT Tarifa_Base FROM Servicio_Adicional WHERE ID_Servicio_Ad = @id";
                MySqlParameter[] pTarifa = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idServicio } };
                DataTable dtTarifa = ConexionBD.ObtenerDatosSQL(queryTarifa, pTarifa);
                decimal tarifa = 0;
                if (dtTarifa != null && dtTarifa.Rows.Count > 0 && dtTarifa.Rows[0]["Tarifa_Base"] != DBNull.Value)
                    tarifa = Convert.ToDecimal(dtTarifa.Rows[0]["Tarifa_Base"]);

                string queryInsert = "INSERT INTO Serv_Ad_Pres (ID_Servicio_Ad, ID_Matricula, Fecha, Importe, Observaciones) " +
                                     "VALUES (@idserv, @idmat, @fecha, @importe, @obs)";

                MySqlParameter[] pInsert = new MySqlParameter[]
                {
                    new MySqlParameter("@idserv", MySqlDbType.Int32) { Value = idServicio },
                    new MySqlParameter("@idmat", MySqlDbType.Int32) { Value = idMatricula },
                    new MySqlParameter("@fecha", MySqlDbType.Date) { Value = fechaServicio },
                    new MySqlParameter("@importe", MySqlDbType.Decimal) { Value = tarifa },
                    new MySqlParameter("@obs", MySqlDbType.VarChar) { Value = observaciones }
                };

                ConexionBD.EjecutarSQL(queryInsert, pInsert);
                MessageBox.Show("Servicio registrado correctamente.");
                CargarServiciosPrestados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar servicio: " + ex.Message);
            }
        }

        private void btnConsultarServicios_Click(object sender, EventArgs e)
        {
            CargarServiciosPrestados();
        }
    }
}
