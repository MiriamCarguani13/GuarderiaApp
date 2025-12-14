namespace GuarderiaApp
{
    partial class FrmTiendaLavanderia
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblNino = new System.Windows.Forms.Label();
            this.cmbNino = new System.Windows.Forms.ComboBox();
            this.lblProductoServicio = new System.Windows.Forms.Label();
            this.cmbProductoServicio = new System.Windows.Forms.ComboBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRegistrarVenta = new System.Windows.Forms.Button();
            this.btnConsultarVentas = new System.Windows.Forms.Button();
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanelMain.SuspendLayout();
            this.flowLayoutPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanelMain
            // 
            this.tableLayoutPanelMain.ColumnCount = 4;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanelMain.Controls.Add(this.lblNino, 0, 0);
            this.tableLayoutPanelMain.Controls.Add(this.cmbNino, 1, 0);
            this.tableLayoutPanelMain.Controls.Add(this.lblProductoServicio, 2, 0);
            this.tableLayoutPanelMain.Controls.Add(this.cmbProductoServicio, 3, 0);
            this.tableLayoutPanelMain.Controls.Add(this.lblCantidad, 0, 1);
            this.tableLayoutPanelMain.Controls.Add(this.txtCantidad, 1, 1);
            this.tableLayoutPanelMain.Controls.Add(this.lblFecha, 2, 1);
            this.tableLayoutPanelMain.Controls.Add(this.dtpFecha, 3, 1);
            this.tableLayoutPanelMain.Controls.Add(this.flowLayoutPanelButtons, 0, 2);
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            this.tableLayoutPanelMain.RowCount = 3;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(800, 80);
            this.tableLayoutPanelMain.TabIndex = 0;
            // 
            // lblNino
            // 
            this.lblNino.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNino.AutoSize = true;
            this.lblNino.Location = new System.Drawing.Point(3, 12);
            this.lblNino.Name = "lblNino";
            this.lblNino.Size = new System.Drawing.Size(38, 16);
            this.lblNino.TabIndex = 0;
            this.lblNino.Text = "Niño:";
            // 
            // cmbNino
            // 
            this.cmbNino.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbNino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNino.FormattingEnabled = true;
            this.cmbNino.Location = new System.Drawing.Point(123, 3);
            this.cmbNino.Name = "cmbNino";
            this.cmbNino.Size = new System.Drawing.Size(274, 24);
            this.cmbNino.TabIndex = 1;
            // 
            // lblProductoServicio
            // 
            this.lblProductoServicio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProductoServicio.AutoSize = true;
            this.lblProductoServicio.Location = new System.Drawing.Point(403, 4);
            this.lblProductoServicio.Name = "lblProductoServicio";
            this.lblProductoServicio.Size = new System.Drawing.Size(114, 32);
            this.lblProductoServicio.TabIndex = 2;
            this.lblProductoServicio.Text = "Producto/Servicio:";
            // 
            // cmbProductoServicio
            // 
            this.cmbProductoServicio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbProductoServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductoServicio.FormattingEnabled = true;
            this.cmbProductoServicio.Location = new System.Drawing.Point(523, 3);
            this.cmbProductoServicio.Name = "cmbProductoServicio";
            this.cmbProductoServicio.Size = new System.Drawing.Size(274, 24);
            this.cmbProductoServicio.TabIndex = 3;
            // 
            // lblCantidad
            // 
            this.lblCantidad.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(3, 52);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(64, 16);
            this.lblCantidad.TabIndex = 4;
            this.lblCantidad.Text = "Cantidad:";
            // 
            // txtCantidad
            // 
            this.txtCantidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCantidad.Location = new System.Drawing.Point(123, 43);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(274, 22);
            this.txtCantidad.TabIndex = 5;
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(403, 52);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(48, 16);
            this.lblFecha.TabIndex = 6;
            this.lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(523, 43);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(274, 22);
            this.dtpFecha.TabIndex = 7;
            // 
            // flowLayoutPanelButtons
            // 
            this.tableLayoutPanelMain.SetColumnSpan(this.flowLayoutPanelButtons, 4);
            this.flowLayoutPanelButtons.Controls.Add(this.btnRegistrarVenta);
            this.flowLayoutPanelButtons.Controls.Add(this.btnConsultarVentas);
            this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelButtons.Location = new System.Drawing.Point(3, 83);
            this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            this.flowLayoutPanelButtons.Size = new System.Drawing.Size(794, 1);
            this.flowLayoutPanelButtons.TabIndex = 8;
            // 
            // btnRegistrarVenta
            // 
            this.btnRegistrarVenta.Location = new System.Drawing.Point(3, 3);
            this.btnRegistrarVenta.Name = "btnRegistrarVenta";
            this.btnRegistrarVenta.Size = new System.Drawing.Size(140, 30);
            this.btnRegistrarVenta.TabIndex = 0;
            this.btnRegistrarVenta.Text = "Registrar Venta/Servicio";
            this.btnRegistrarVenta.UseVisualStyleBackColor = true;
            // 
            // btnConsultarVentas
            // 
            this.btnConsultarVentas.Location = new System.Drawing.Point(149, 3);
            this.btnConsultarVentas.Name = "btnConsultarVentas";
            this.btnConsultarVentas.Size = new System.Drawing.Size(140, 30);
            this.btnConsultarVentas.TabIndex = 1;
            this.btnConsultarVentas.Text = "Consultar Ventas";
            this.btnConsultarVentas.UseVisualStyleBackColor = true;
            // 
            // dgvVentas
            // 
            this.dgvVentas.AllowUserToAddRows = false;
            this.dgvVentas.AllowUserToDeleteRows = false;
            this.dgvVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVentas.Location = new System.Drawing.Point(0, 80);
            this.dgvVentas.Name = "dgvVentas";
            this.dgvVentas.ReadOnly = true;
            this.dgvVentas.RowHeadersWidth = 51;
            this.dgvVentas.RowTemplate.Height = 24;
            this.dgvVentas.Size = new System.Drawing.Size(800, 370);
            this.dgvVentas.TabIndex = 1;
            // 
            // FrmTiendaLavanderia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvVentas);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmTiendaLavanderia";
            this.Text = "Tienda y Lavandería";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmTiendaLavanderia_Load);
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelMain.PerformLayout();
            this.flowLayoutPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Label lblNino;
        private System.Windows.Forms.ComboBox cmbNino;
        private System.Windows.Forms.Label lblProductoServicio;
        private System.Windows.Forms.ComboBox cmbProductoServicio;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
        private System.Windows.Forms.Button btnRegistrarVenta;
        private System.Windows.Forms.Button btnConsultarVentas;
        private System.Windows.Forms.DataGridView dgvVentas;
    }
}