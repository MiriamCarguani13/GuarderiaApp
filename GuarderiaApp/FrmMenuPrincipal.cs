using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuarderiaApp
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
            // Wire button events
            this.Load += FrmMenuPrincipal_Load;
            this.btnNinos.Click += btnNinos_Click;
            this.btnAsistencia.Click += btnAsistencia_Click;
            this.btnFacturacion.Click += btnFacturacion_Click;
            this.btnServicios.Click += btnServicios_Click;
            this.btnTienda.Click += btnTienda_Click;
            this.btnReportes.Click += btnReportes_Click;
            this.btnSalir.Click += btnSalir_Click;
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            if (ConexionBD.ProbarConexion())
            {
                MessageBox.Show("¡Conexión exitosa a la base de datos guarderia!", "Conexión OK",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se pudo conectar a la base de datos. Verifica MySQL y la cadena de conexión.",
                                "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNinos_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmNinos())
            {
                frm.ShowDialog();
            }
        }

        private void btnAsistencia_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmAsistencia())
            {
                frm.ShowDialog();
            }
        }

        private void btnFacturacion_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmFacturacion())
            {
                frm.ShowDialog();
            }
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmServiciosAdicionales())
            {
                frm.ShowDialog();
            }
        }

        private void btnTienda_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmTiendaLavanderia())
            {
                frm.ShowDialog();
            }
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmReportes())
            {
                frm.ShowDialog();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

    }
}