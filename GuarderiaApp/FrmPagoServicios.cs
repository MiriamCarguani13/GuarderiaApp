using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace GuarderiaApp
{
    public partial class FrmPagoServicios : Form
    {
        public FrmPagoServicios()
        {
            InitializeComponent();
            this.btnCalcularMonto.Click += btnCalcularMonto_Click;
            this.btnRealizarPago.Click += btnRealizarPago_Click;
            this.btnCargarPagos.Click += btnCargarPagos_Click;
        }

        private void FrmPagoServicios_Load(object sender, EventArgs e)
        {
            CargarNinos();
            CargarServicios();
            CargarPagos();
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
            // Build a basic list of services: Asistencia, Consumo_Menu (comida), plus Servicio_Adicional entries
            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("Nombre");

            dt.Rows.Add("ASIS", "Asistencia");
            dt.Rows.Add("COM", "Comida (Consumo)");

            string queryServicios = "SELECT ID_Servicio_Ad, Nombre_Servicio FROM Servicio_Adicional";
            DataTable dtServicios = ConexionBD.ObtenerDatosSQL(queryServicios, null);
            if (dtServicios != null)
            {
                foreach (DataRow r in dtServicios.Rows)
                {
                    dt.Rows.Add(r["ID_Servicio_Ad"].ToString(), r["Nombre_Servicio"].ToString());
                }
            }

            cmbServicio.DisplayMember = "Nombre";
            cmbServicio.ValueMember = "Id";
            cmbServicio.DataSource = dt;
        }

        private void btnCalcularMonto_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbNino.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un niño.");
                    return;
                }

                int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
                decimal montoTotal = 0;

                // Sumar consumo de comida
                string queryComida = "SELECT IFNULL(SUM(Costo_Comida),0) AS Total_Comida FROM Consumo_Menu WHERE ID_Matricula = @id";
                MySqlParameter[] p1 = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula } };
                DataTable dtComida = ConexionBD.ObtenerDatosSQL(queryComida, p1);
                if (dtComida != null && dtComida.Rows.Count > 0 && dtComida.Rows[0]["Total_Comida"] != DBNull.Value)
                    montoTotal += Convert.ToDecimal(dtComida.Rows[0]["Total_Comida"]);

                // Sumar servicios adicionales
                string queryServ = "SELECT IFNULL(SUM(Importe),0) AS Total_Serv FROM Serv_Ad_Pres WHERE ID_Matricula = @id";
                DataTable dtServ = ConexionBD.ObtenerDatosSQL(queryServ, p1);
                if (dtServ != null && dtServ.Rows.Count > 0 && dtServ.Rows[0]["Total_Serv"] != DBNull.Value)
                    montoTotal += Convert.ToDecimal(dtServ.Rows[0]["Total_Serv"]);

                txtMontoPagar.Text = montoTotal.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular monto: " + ex.Message);
            }
        }

        private void btnRealizarPago_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbNino.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un niño.");
                    return;
                }
                decimal montoPago = 0;
                if (!decimal.TryParse(txtMontoPagar.Text, out montoPago))
                {
                    MessageBox.Show("Monto inválido.");
                    return;
                }

                int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
                DateTime fechaPago = DateTime.Now;

                // Registrar pago y asociarlo a la factura pendiente (si existe)
                string queryPago = "INSERT INTO Pago (Monto_Pago, Metodo_Pago, Fecha_Pago, ID_Factura) " +
                                   "VALUES (@monto, @metodo, @fecha, (SELECT ID_Factura FROM Factura WHERE ID_Matricula = @id AND Estado = 'Pendiente' LIMIT 1))";

                MySqlParameter[] pPago = new MySqlParameter[] {
                    new MySqlParameter("@monto", MySqlDbType.Decimal) { Value = montoPago },
                    new MySqlParameter("@metodo", MySqlDbType.VarChar) { Value = "Efectivo" },
                    new MySqlParameter("@fecha", MySqlDbType.DateTime) { Value = fechaPago },
                    new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula }
                };

                ConexionBD.EjecutarSQL(queryPago, pPago);

                // Actualizar facturas pendientes del niño a 'Pagada'
                string queryActualizar = "UPDATE Factura SET Estado = 'Pagada' WHERE ID_Matricula = @id AND Estado = 'Pendiente'";
                MySqlParameter[] pUpd = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula } };
                ConexionBD.EjecutarSQL(queryActualizar, pUpd);

                MessageBox.Show("Pago realizado correctamente.");
                CargarPagos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar pago: " + ex.Message);
            }
        }

        private void CargarPagos()
        {
            if (cmbNino.SelectedValue == null)
                return;

            int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
            string query = "SELECT p.Monto_Pago, p.Metodo_Pago, p.Fecha_Pago " +
                           "FROM Pago p " +
                           "JOIN Factura f ON p.ID_Factura = f.ID_Factura " +
                           "WHERE f.ID_Matricula = @id";

            MySqlParameter[] p = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula } };
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, p);
            dataGridViewPagos.DataSource = dt;
        }

        private void btnCargarPagos_Click(object sender, EventArgs e)
        {
            CargarPagos();
        }
    }
}
