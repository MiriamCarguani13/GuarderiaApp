using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace GuarderiaApp
{
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
            btnGenerarReporteFacturacion.Click += btnGenerarReporteFacturacion_Click;
            btnGenerarReporteServicios.Click += btnGenerarReporteServicios_Click;
            btnGenerarReporteVentas.Click += btnGenerarReporteVentas_Click;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            // Populate months (format: MM/yyyy)
            for (int m = 1; m <= 12; m++)
            {
                cmbMesAnho.Items.Add(new DateTime(DateTime.Now.Year, m, 1).ToString("MM/yyyy"));
            }
            if (cmbMesAnho.Items.Count > 0)
                cmbMesAnho.SelectedIndex = DateTime.Now.Month - 1;
        }

        private void btnGenerarReporteFacturacion_Click(object sender, EventArgs e)
        {
            if (cmbMesAnho.SelectedItem == null)
            {
                MessageBox.Show("Seleccione mes/año.");
                return;
            }

            var parts = cmbMesAnho.SelectedItem.ToString().Split('/');
            int mes = Convert.ToInt32(parts[0]);
            int anho = Convert.ToInt32(parts[1]);

            string query = "SELECT n.Nombre, f.Periodo_Mes, f.Periodo_Anho, IFNULL(SUM(c.Costo_Comida),0) AS Total_Comidas, f.Estado " +
                           "FROM NINO n " +
                           "JOIN Factura f ON n.ID_Matricula = f.ID_Matricula " +
                           "LEFT JOIN Consumo_Menu c ON n.ID_Matricula = c.ID_Matricula AND MONTH(c.Fecha) = @mes AND YEAR(c.Fecha) = @anho " +
                           "WHERE f.Periodo_Mes = @mes AND f.Periodo_Anho = @anho " +
                           "GROUP BY n.ID_Matricula, f.Periodo_Mes, f.Periodo_Anho, f.Estado";

            MySqlParameter[] p = new MySqlParameter[] {
                new MySqlParameter("@mes", MySqlDbType.Int32) { Value = mes },
                new MySqlParameter("@anho", MySqlDbType.Int32) { Value = anho }
            };

            DataTable dt = ConexionBD.ObtenerDatosSQL(query, p);
            dataGridViewReportes.DataSource = dt;
        }

        private void btnGenerarReporteServicios_Click(object sender, EventArgs e)
        {
            if (cmbMesAnho.SelectedItem == null)
            {
                MessageBox.Show("Seleccione mes/año.");
                return;
            }

            var parts = cmbMesAnho.SelectedItem.ToString().Split('/');
            int mes = Convert.ToInt32(parts[0]);
            int anho = Convert.ToInt32(parts[1]);

            string query = "SELECT n.Nombre, sa.Nombre_Servicio, sap.Fecha, sap.Importe " +
                           "FROM Serv_Ad_Pres sap " +
                           "JOIN NINO n ON sap.ID_Matricula = n.ID_Matricula " +
                           "JOIN Servicio_Adicional sa ON sap.ID_Servicio_Ad = sa.ID_Servicio_Ad " +
                           "WHERE MONTH(sap.Fecha) = @mes AND YEAR(sap.Fecha) = @anho";

            MySqlParameter[] p = new MySqlParameter[] {
                new MySqlParameter("@mes", MySqlDbType.Int32) { Value = mes },
                new MySqlParameter("@anho", MySqlDbType.Int32) { Value = anho }
            };

            DataTable dt = ConexionBD.ObtenerDatosSQL(query, p);
            dataGridViewReportes.DataSource = dt;
        }

        private void btnGenerarReporteVentas_Click(object sender, EventArgs e)
        {
            if (cmbMesAnho.SelectedItem == null)
            {
                MessageBox.Show("Seleccione mes/año.");
                return;
            }

            var parts = cmbMesAnho.SelectedItem.ToString().Split('/');
            int mes = Convert.ToInt32(parts[0]);
            int anho = Convert.ToInt32(parts[1]);

            string query = "SELECT t.Fecha_Venta, p.Nombre_Producto, dv.Cantidad, dv.Subtotal " +
                           "FROM Tienda t " +
                           "JOIN Detalle_Venta dv ON t.ID_Venta = dv.ID_Venta " +
                           "JOIN Producto_Tienda p ON dv.ID_Producto = p.ID_Producto " +
                           "WHERE MONTH(t.Fecha_Venta) = @mes AND YEAR(t.Fecha_Venta) = @anho";

            MySqlParameter[] p = new MySqlParameter[] {
                new MySqlParameter("@mes", MySqlDbType.Int32) { Value = mes },
                new MySqlParameter("@anho", MySqlDbType.Int32) { Value = anho }
            };

            DataTable dt = ConexionBD.ObtenerDatosSQL(query, p);
            dataGridViewReportes.DataSource = dt;
        }
    }
}
