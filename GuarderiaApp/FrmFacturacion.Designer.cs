namespace GuarderiaApp
{
    partial class FrmFacturacion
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
            this.lblFechaFacturacion = new System.Windows.Forms.Label();
            this.dtpFechaFacturacion = new System.Windows.Forms.DateTimePicker();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGenerarFactura = new System.Windows.Forms.Button();
            this.btnPagarFactura = new System.Windows.Forms.Button();
            this.btnCargarFacturas = new System.Windows.Forms.Button();
            this.dgvFacturas = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanelMain.SuspendLayout();
            this.flowLayoutPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturas)).BeginInit();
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
            this.tableLayoutPanelMain.Controls.Add(this.lblFechaFacturacion, 2, 0);
            this.tableLayoutPanelMain.Controls.Add(this.dtpFechaFacturacion, 3, 0);
            this.tableLayoutPanelMain.Controls.Add(this.flowLayoutPanelButtons, 0, 1);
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
            // lblFechaFacturacion
            // 
            this.lblFechaFacturacion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFechaFacturacion.AutoSize = true;
            this.lblFechaFacturacion.Location = new System.Drawing.Point(403, 4);
            this.lblFechaFacturacion.Name = "lblFechaFacturacion";
            this.lblFechaFacturacion.Size = new System.Drawing.Size(80, 32);
            this.lblFechaFacturacion.TabIndex = 2;
            this.lblFechaFacturacion.Text = "Fecha Facturación:";
            // 
            // dtpFechaFacturacion
            // 
            this.dtpFechaFacturacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFechaFacturacion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaFacturacion.Location = new System.Drawing.Point(523, 3);
            this.dtpFechaFacturacion.Name = "dtpFechaFacturacion";
            this.dtpFechaFacturacion.Size = new System.Drawing.Size(274, 22);
            this.dtpFechaFacturacion.TabIndex = 3;
            // 
            // flowLayoutPanelButtons
            // 
            this.tableLayoutPanelMain.SetColumnSpan(this.flowLayoutPanelButtons, 4);
            this.flowLayoutPanelButtons.Controls.Add(this.btnGenerarFactura);
            this.flowLayoutPanelButtons.Controls.Add(this.btnPagarFactura);
            this.flowLayoutPanelButtons.Controls.Add(this.btnCargarFacturas);
            this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelButtons.Location = new System.Drawing.Point(3, 43);
            this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            this.flowLayoutPanelButtons.Size = new System.Drawing.Size(794, 34);
            this.flowLayoutPanelButtons.TabIndex = 4;
            // 
            // btnGenerarFactura
            // 
            this.btnGenerarFactura.Location = new System.Drawing.Point(3, 3);
            this.btnGenerarFactura.Name = "btnGenerarFactura";
            this.btnGenerarFactura.Size = new System.Drawing.Size(140, 30);
            this.btnGenerarFactura.TabIndex = 0;
            this.btnGenerarFactura.Text = "Generar Factura";
            this.btnGenerarFactura.UseVisualStyleBackColor = true;
            // 
            // btnPagarFactura
            // 
            this.btnPagarFactura.Location = new System.Drawing.Point(149, 3);
            this.btnPagarFactura.Name = "btnPagarFactura";
            this.btnPagarFactura.Size = new System.Drawing.Size(140, 30);
            this.btnPagarFactura.TabIndex = 1;
            this.btnPagarFactura.Text = "Pagar Factura";
            this.btnPagarFactura.UseVisualStyleBackColor = true;
            // 
            // btnCargarFacturas
            // 
            this.btnCargarFacturas.Location = new System.Drawing.Point(295, 3);
            this.btnCargarFacturas.Name = "btnCargarFacturas";
            this.btnCargarFacturas.Size = new System.Drawing.Size(140, 30);
            this.btnCargarFacturas.TabIndex = 2;
            this.btnCargarFacturas.Text = "Cargar Facturas";
            this.btnCargarFacturas.UseVisualStyleBackColor = true;
            // 
            // dgvFacturas
            // 
            this.dgvFacturas.AllowUserToAddRows = false;
            this.dgvFacturas.AllowUserToDeleteRows = false;
            this.dgvFacturas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacturas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFacturas.Location = new System.Drawing.Point(0, 80);
            this.dgvFacturas.Name = "dgvFacturas";
            this.dgvFacturas.ReadOnly = true;
            this.dgvFacturas.RowHeadersWidth = 51;
            this.dgvFacturas.RowTemplate.Height = 24;
            this.dgvFacturas.Size = new System.Drawing.Size(800, 370);
            this.dgvFacturas.TabIndex = 1;
            // 
            // FrmFacturacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvFacturas);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmFacturacion";
            this.Text = "Generación de Facturas";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmFacturacion_Load);
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelMain.PerformLayout();
            this.flowLayoutPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Label lblNino;
        private System.Windows.Forms.ComboBox cmbNino;
        private System.Windows.Forms.Label lblFechaFacturacion;
        private System.Windows.Forms.DateTimePicker dtpFechaFacturacion;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
        private System.Windows.Forms.Button btnGenerarFactura;
        private System.Windows.Forms.Button btnPagarFactura;
        private System.Windows.Forms.Button btnCargarFacturas;
        private System.Windows.Forms.DataGridView dgvFacturas;
    }
}