namespace GuarderiaApp
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnNinos = new System.Windows.Forms.Button();
            this.btnAsistencia = new System.Windows.Forms.Button();
            this.btnFacturacion = new System.Windows.Forms.Button();
            this.btnServicios = new System.Windows.Forms.Button();
            this.btnTienda = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.btnNinos, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnAsistencia, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnFacturacion, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnServicios, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnTienda, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnReportes, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnSalir, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnNinos
            // 
            this.btnNinos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNinos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnNinos.ForeColor = System.Drawing.Color.White;
            this.btnNinos.BackColor = System.Drawing.Color.LightGreen;
            this.btnNinos.Location = new System.Drawing.Point(3, 3);
            this.btnNinos.Name = "btnNinos";
            this.btnNinos.Size = new System.Drawing.Size(260, 144);
            this.btnNinos.TabIndex = 0;
            this.btnNinos.Text = "Gestión de Niños";
            this.btnNinos.UseVisualStyleBackColor = false;
            // 
            // btnAsistencia
            // 
            this.btnAsistencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAsistencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnAsistencia.ForeColor = System.Drawing.Color.White;
            this.btnAsistencia.BackColor = System.Drawing.Color.SkyBlue;
            this.btnAsistencia.Location = new System.Drawing.Point(269, 3);
            this.btnAsistencia.Name = "btnAsistencia";
            this.btnAsistencia.Size = new System.Drawing.Size(260, 144);
            this.btnAsistencia.TabIndex = 1;
            this.btnAsistencia.Text = "Registro Diario";
            this.btnAsistencia.UseVisualStyleBackColor = false;
            // 
            // btnFacturacion
            // 
            this.btnFacturacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFacturacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnFacturacion.ForeColor = System.Drawing.Color.White;
            this.btnFacturacion.BackColor = System.Drawing.Color.Orange;
            this.btnFacturacion.Location = new System.Drawing.Point(535, 3);
            this.btnFacturacion.Name = "btnFacturacion";
            this.btnFacturacion.Size = new System.Drawing.Size(262, 144);
            this.btnFacturacion.TabIndex = 2;
            this.btnFacturacion.Text = "Facturación Mensual";
            this.btnFacturacion.UseVisualStyleBackColor = false;
            // 
            // btnServicios
            // 
            this.btnServicios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnServicios.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnServicios.ForeColor = System.Drawing.Color.White;
            this.btnServicios.BackColor = System.Drawing.Color.MediumPurple;
            this.btnServicios.Location = new System.Drawing.Point(3, 153);
            this.btnServicios.Name = "btnServicios";
            this.btnServicios.Size = new System.Drawing.Size(260, 144);
            this.btnServicios.TabIndex = 3;
            this.btnServicios.Text = "Servicios Adicionales";
            this.btnServicios.UseVisualStyleBackColor = false;
            // 
            // btnTienda
            // 
            this.btnTienda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTienda.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnTienda.ForeColor = System.Drawing.Color.White;
            this.btnTienda.BackColor = System.Drawing.Color.Gold;
            this.btnTienda.Location = new System.Drawing.Point(269, 153);
            this.btnTienda.Name = "btnTienda";
            this.btnTienda.Size = new System.Drawing.Size(260, 144);
            this.btnTienda.TabIndex = 4;
            this.btnTienda.Text = "Tienda y Lavandería";
            this.btnTienda.UseVisualStyleBackColor = false;
            // 
            // btnReportes
            // 
            this.btnReportes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReportes.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnReportes.ForeColor = System.Drawing.Color.White;
            this.btnReportes.BackColor = System.Drawing.Color.DarkBlue;
            this.btnReportes.Location = new System.Drawing.Point(535, 153);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(262, 144);
            this.btnReportes.TabIndex = 5;
            this.btnReportes.Text = "Reportes";
            this.btnReportes.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            this.btnSalir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.BackColor = System.Drawing.Color.Gray;
            this.btnSalir.Location = new System.Drawing.Point(3, 303);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(260, 144);
            this.btnSalir.TabIndex = 6;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmMenuPrincipal";
            this.Text = "Sistema de Gestión - Guardería";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMenuPrincipal_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnNinos;
        private System.Windows.Forms.Button btnAsistencia;
        private System.Windows.Forms.Button btnFacturacion;
        private System.Windows.Forms.Button btnServicios;
        private System.Windows.Forms.Button btnTienda;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnSalir;
    }
}

