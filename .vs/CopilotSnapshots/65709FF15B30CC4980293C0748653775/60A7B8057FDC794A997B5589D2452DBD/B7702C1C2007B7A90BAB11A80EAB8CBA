using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace GuarderiaApp
{
    public partial class FrmFacturacion : Form
    {
        public FrmFacturacion()
        {
            InitializeComponent();
            this.btnGenerarFactura.Click += btnGenerarFactura_Click;
            this.btnPagarFactura.Click += btnPagarFactura_Click;
            this.btnCargarFacturas.Click += btnCargarFacturas_Click;
        }

        private void FrmFacturacion_Load(object sender, EventArgs e)
        {
            CargarNinos();
            CargarFacturas();
        }

        private void CargarNinos()
        {
            string query = "SELECT ID_Matricula, Nombre FROM NINO";
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, null);
            cmbNino.DisplayMember = "Nombre";
            cmbNino.ValueMember = "ID_Matricula";
            cmbNino.DataSource = dt;
        }

        private void CargarFacturas()
        {
            if (cmbNino.SelectedValue == null)
                return;

            string idStr = cmbNino.SelectedValue.ToString();
            string query = "SELECT f.ID_Factura, f.Periodo_Mes, f.Periodo_Anho, f.Fecha_Emision, f.Fecha_Vencimiento, f.Estado " +
                           "FROM Factura f " +
                           "JOIN NINO n ON f.ID_Matricula = n.ID_Matricula " +
                           "WHERE n.ID_Matricula = @id";

            MySqlParameter[] parametros = new MySqlParameter[]
            {
                new MySqlParameter("@id", MySqlDbType.Int32) { Value = Convert.ToInt32(idStr) }
            };

            DataTable dt = ConexionBD.ObtenerDatosSQL(query, parametros);
            dgvFacturas.DataSource = dt;
        }

        private void btnGenerarFactura_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbNino.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un niño.");
                    return;
                }

                int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
                DateTime fechaFactura = dtpFechaFacturacion.Value;
                int periodoMes = fechaFactura.Month;
                int periodoAnho = fechaFactura.Year;

                // Obtener el costo fijo del niño
                string queryCosto = "SELECT Costo_Fijo_Mensual FROM NINO WHERE ID_Matricula = @id";
                MySqlParameter[] pCosto = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula } };
                DataTable dtCosto = ConexionBD.ObtenerDatosSQL(queryCosto, pCosto);
                if (dtCosto == null || dtCosto.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontró información del niño seleccionado.");
                    return;
                }

                decimal costoFijo = 0;
                if (dtCosto.Rows[0]["Costo_Fijo_Mensual"] != DBNull.Value)
                    costoFijo = Convert.ToDecimal(dtCosto.Rows[0]["Costo_Fijo_Mensual"]);

                // Calcular el total de comidas
                string queryComidas = "SELECT SUM(Costo_Comida) AS Total_Comidas FROM Consumo_Menu WHERE ID_Matricula = @id AND MONTH(Fecha) = @mes AND YEAR(Fecha) = @anho";
                MySqlParameter[] pCom = new MySqlParameter[]
                {
                    new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula },
                    new MySqlParameter("@mes", MySqlDbType.Int32) { Value = periodoMes },
                    new MySqlParameter("@anho", MySqlDbType.Int32) { Value = periodoAnho }
                };
                DataTable dtComidas = ConexionBD.ObtenerDatosSQL(queryComidas, pCom);
                decimal totalComidas = 0;
                if (dtComidas != null && dtComidas.Rows.Count > 0 && dtComidas.Rows[0]["Total_Comidas"] != DBNull.Value)
                    totalComidas = Convert.ToDecimal(dtComidas.Rows[0]["Total_Comidas"]);

                decimal totalFactura = costoFijo + totalComidas;

                // Insertar la factura en la base de datos utilizando parámetros
                string queryFactura = "INSERT INTO Factura (Periodo_Mes, Periodo_Anho, Fecha_Emision, Fecha_Vencimiento, Estado, ID_Matricula, CI, Total) " +
                                      "VALUES (@mes, @anho, @emitido, @vencimiento, @estado, @id, @ci, @total)";

                // Obtener CI del pagador (si existe)
                string queryCI = "SELECT CI FROM Rol_persona_nino WHERE ID_Matricula = @id AND Tipo_Rol LIKE '%Pagador%' LIMIT 1";
                DataTable dtCI = ConexionBD.ObtenerDatosSQL(queryCI, pCosto);
                object ciValue = DBNull.Value;
                if (dtCI != null && dtCI.Rows.Count > 0)
                    ciValue = dtCI.Rows[0]["CI"];

                MySqlParameter[] pFactura = new MySqlParameter[]
                {
                    new MySqlParameter("@mes", MySqlDbType.Int32) { Value = periodoMes },
                    new MySqlParameter("@anho", MySqlDbType.Int32) { Value = periodoAnho },
                    new MySqlParameter("@emitido", MySqlDbType.Date) { Value = DateTime.Now.Date },
                    new MySqlParameter("@vencimiento", MySqlDbType.Date) { Value = DateTime.Now.AddDays(10).Date },
                    new MySqlParameter("@estado", MySqlDbType.VarChar) { Value = "Pendiente" },
                    new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula },
                    new MySqlParameter("@ci", MySqlDbType.VarChar) { Value = ciValue },
                    new MySqlParameter("@total", MySqlDbType.Decimal) { Value = totalFactura }
                };

                ConexionBD.EjecutarSQL(queryFactura, pFactura);

                MessageBox.Show("Factura generada correctamente.");
                CargarFacturas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar factura: " + ex.Message);
            }
        }

        private void btnPagarFactura_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvFacturas.SelectedRows.Count > 0)
                {
                    var cell = dgvFacturas.SelectedRows[0].Cells["ID_Factura"];
                    if (cell == null || cell.Value == null)
                    {
                        MessageBox.Show("Seleccione una factura válida.");
                        return;
                    }

                    int idFactura = Convert.ToInt32(cell.Value);
                    string query = "UPDATE Factura SET Estado = 'Pagada' WHERE ID_Factura = @id";
                    MySqlParameter[] p = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idFactura } };
                    ConexionBD.EjecutarSQL(query, p);
                    MessageBox.Show("Factura marcada como pagada.");
                    CargarFacturas();
                }
                else
                {
                    MessageBox.Show("Seleccione una factura para pagar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al pagar factura: " + ex.Message);
            }
        }

        private void btnCargarFacturas_Click(object sender, EventArgs e)
        {
            CargarFacturas();
        }
    }
}
