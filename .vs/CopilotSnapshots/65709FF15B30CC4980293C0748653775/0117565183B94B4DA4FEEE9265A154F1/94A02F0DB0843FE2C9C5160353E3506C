using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace GuarderiaApp
{
    public partial class FrmTiendaLavanderia : Form
    {
        public FrmTiendaLavanderia()
        {
            InitializeComponent();
            this.btnRegistrarVenta.Click += btnRegistrarVenta_Click;
            this.btnConsultarVentas.Click += btnConsultarVentas_Click;
        }

        private void FrmTiendaLavanderia_Load(object sender, EventArgs e)
        {
            CargarNinos();
            CargarProductos();
            CargarVentas();
        }

        private void CargarNinos()
        {
            string queryNinos = "SELECT ID_Matricula, Nombre FROM NINO";
            DataTable dtNinos = ConexionBD.ObtenerDatosSQL(queryNinos, null);
            cmbNino.DisplayMember = "Nombre";
            cmbNino.ValueMember = "ID_Matricula";
            cmbNino.DataSource = dtNinos;
        }

        private void CargarProductos()
        {
            string queryProductos = "SELECT ID_Producto, Nombre_Producto, Precio_Unitario FROM Producto_Tienda";
            DataTable dtProductos = ConexionBD.ObtenerDatosSQL(queryProductos, null);
            cmbProductoServicio.DisplayMember = "Nombre_Producto";
            cmbProductoServicio.ValueMember = "ID_Producto";
            cmbProductoServicio.DataSource = dtProductos;
        }

        private void CargarVentas()
        {
            if (cmbNino.SelectedValue == null)
                return;

            int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
            string query = "SELECT t.Fecha_Venta, p.Nombre_Producto, dv.Cantidad, dv.Subtotal " +
                           "FROM Tienda t " +
                           "JOIN Detalle_Venta dv ON t.ID_Venta = dv.ID_Venta " +
                           "JOIN Producto_Tienda p ON dv.ID_Producto = p.ID_Producto " +
                           "WHERE t.ID_Matricula = @id";

            MySqlParameter[] p = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idMatricula } };
            DataTable dt = ConexionBD.ObtenerDatosSQL(query, p);
            dgvVentas.DataSource = dt;
        }

        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbNino.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un niño.");
                    return;
                }
                if (cmbProductoServicio.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un producto o servicio.");
                    return;
                }

                int idMatricula = Convert.ToInt32(cmbNino.SelectedValue);
                int idProducto = Convert.ToInt32(cmbProductoServicio.SelectedValue);
                int cantidad = 1;
                if (!string.IsNullOrEmpty(txtCantidad.Text) && !int.TryParse(txtCantidad.Text.Trim(), out cantidad))
                {
                    MessageBox.Show("Ingrese una cantidad válida.");
                    return;
                }

                DateTime fecha = dtpFecha.Value.Date;

                // Obtener precio unitario
                string queryPrecio = "SELECT Precio_Unitario FROM Producto_Tienda WHERE ID_Producto = @id";
                MySqlParameter[] pPrecio = new MySqlParameter[] { new MySqlParameter("@id", MySqlDbType.Int32) { Value = idProducto } };
                DataTable dtPrecio = ConexionBD.ObtenerDatosSQL(queryPrecio, pPrecio);
                decimal precioUnitario = 0;
                if (dtPrecio != null && dtPrecio.Rows.Count > 0 && dtPrecio.Rows[0][0] != DBNull.Value)
                    precioUnitario = Convert.ToDecimal(dtPrecio.Rows[0][0]);

                decimal subtotal = precioUnitario * cantidad;

                // Insertar venta/servicio en Tienda table
                string queryVenta = "INSERT INTO Tienda (Fecha_Venta, Tipo_Pago, ID_Matricula) VALUES (@fecha, @tipo, @idmat)";
                MySqlParameter[] pVenta = new MySqlParameter[] {
                    new MySqlParameter("@fecha", MySqlDbType.Date) { Value = fecha },
                    new MySqlParameter("@tipo", MySqlDbType.VarChar) { Value = "Efectivo" },
                    new MySqlParameter("@idmat", MySqlDbType.Int32) { Value = idMatricula }
                };
                ConexionBD.EjecutarSQL(queryVenta, pVenta);

                // Obtener último id de venta
                string queryVentaId = "SELECT LAST_INSERT_ID() AS id";
                DataTable dtVentaId = ConexionBD.ObtenerDatosSQL(queryVentaId, null);
                int idVenta = 0;
                if (dtVentaId != null && dtVentaId.Rows.Count > 0)
                    idVenta = Convert.ToInt32(dtVentaId.Rows[0]["id"]);

                // Insertar detalle
                string queryDetalle = "INSERT INTO Detalle_Venta (ID_Venta, ID_Producto, Cantidad, Precio_Unitario, Subtotal) " +
                                      "VALUES (@idventa, @idprod, @cant, @pu, @sub)";
                MySqlParameter[] pDetalle = new MySqlParameter[] {
                    new MySqlParameter("@idventa", MySqlDbType.Int32) { Value = idVenta },
                    new MySqlParameter("@idprod", MySqlDbType.Int32) { Value = idProducto },
                    new MySqlParameter("@cant", MySqlDbType.Int32) { Value = cantidad },
                    new MySqlParameter("@pu", MySqlDbType.Decimal) { Value = precioUnitario },
                    new MySqlParameter("@sub", MySqlDbType.Decimal) { Value = subtotal }
                };

                ConexionBD.EjecutarSQL(queryDetalle, pDetalle);

                MessageBox.Show("Venta registrada correctamente.");
                CargarVentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar venta: " + ex.Message);
            }
        }

        private void btnConsultarVentas_Click(object sender, EventArgs e)
        {
            CargarVentas();
        }
    }
}
