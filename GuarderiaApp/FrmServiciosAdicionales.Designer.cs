namespace GuarderiaApp
{
    partial class FrmServiciosAdicionales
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
            this.lblServicio = new System.Windows.Forms.Label();
            this.cmbServicio = new System.Windows.Forms.ComboBox();
            this.lblFechaServicio = new System.Windows.Forms.Label();
            this.dtpFechaServicio = new System.Windows.Forms.DateTimePicker();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRegistrarServicio = new System.Windows.Forms.Button();
            this.btnConsultarServicios = new System.Windows.Forms.Button();
            this.dgvServicios = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanelMain.SuspendLayout();
            this.flowLayoutPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicios)).BeginInit();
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
            this.tableLayoutPanelMain.Controls.Add(this.lblServicio, 2, 0);
            this.tableLayoutPanelMain.Controls.Add(this.cmbServicio, 3, 0);
            this.tableLayoutPanelMain.Controls.Add(this.lblFechaServicio, 0, 1);
            this.tableLayoutPanelMain.Controls.Add(this.dtpFechaServicio, 1, 1);
            this.tableLayoutPanelMain.Controls.Add(this.lblObservaciones, 2, 1);
            this.tableLayoutPanelMain.Controls.Add(this.txtObservaciones, 3, 1);
            this.tableLayoutPanelMain.Controls.Add(this.flowLayoutPanelButtons, 0, 2);
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            this.tableLayoutPanelMain.RowCount = 3;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(800, 140);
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
            // lblServicio
            // 
            this.lblServicio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblServicio.AutoSize = true;
            this.lblServicio.Location = new System.Drawing.Point(403, 12);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(59, 16);
            this.lblServicio.TabIndex = 2;
            this.lblServicio.Text = "Servicio:";
            // 
            // cmbServicio
            // 
            this.cmbServicio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServicio.FormattingEnabled = true;
            this.cmbServicio.Location = new System.Drawing.Point(523, 3);
            this.cmbServicio.Name = "cmbServicio";
            this.cmbServicio.Size = new System.Drawing.Size(274, 24);
            this.cmbServicio.TabIndex = 3;
            // 
            // lblFechaServicio
            // 
            this.lblFechaServicio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFechaServicio.AutoSize = true;
            this.lblFechaServicio.Location = new System.Drawing.Point(3, 62);
            this.lblFechaServicio.Name = "lblFechaServicio";
            this.lblFechaServicio.Size = new System.Drawing.Size(48, 16);
            this.lblFechaServicio.TabIndex = 4;
            this.lblFechaServicio.Text = "Fecha:";
            // 
            // dtpFechaServicio
            // 
            this.dtpFechaServicio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFechaServicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaServicio.Location = new System.Drawing.Point(123, 43);
            this.dtpFechaServicio.Name = "dtpFechaServicio";
            this.dtpFechaServicio.Size = new System.Drawing.Size(274, 22);
            this.dtpFechaServicio.TabIndex = 5;
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(403, 62);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(102, 16);
            this.lblObservaciones.TabIndex = 6;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtObservaciones.Location = new System.Drawing.Point(523, 43);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(274, 54);
            this.txtObservaciones.TabIndex = 7;
            // 
            // flowLayoutPanelButtons
            // 
            this.tableLayoutPanelMain.SetColumnSpan(this.flowLayoutPanelButtons, 4);
            this.flowLayoutPanelButtons.Controls.Add(this.btnRegistrarServicio);
            this.flowLayoutPanelButtons.Controls.Add(this.btnConsultarServicios);
            this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelButtons.Location = new System.Drawing.Point(3, 103);
            this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            this.flowLayoutPanelButtons.Size = new System.Drawing.Size(794, 34);
            this.flowLayoutPanelButtons.TabIndex = 8;
            // 
            // btnRegistrarServicio
            // 
            this.btnRegistrarServicio.Location = new System.Drawing.Point(3, 3);
            this.btnRegistrarServicio.Name = "btnRegistrarServicio";
            this.btnRegistrarServicio.Size = new System.Drawing.Size(160, 30);
            this.btnRegistrarServicio.TabIndex = 0;
            this.btnRegistrarServicio.Text = "Registrar Servicio";
            this.btnRegistrarServicio.UseVisualStyleBackColor = true;
            this.btnRegistrarServicio.Click += new System.EventHandler(this.btnRegistrarServicio_Click);
            // 
            // btnConsultarServicios
            // 
            this.btnConsultarServicios.Location = new System.Drawing.Point(169, 3);
            this.btnConsultarServicios.Name = "btnConsultarServicios";
            this.btnConsultarServicios.Size = new System.Drawing.Size(160, 30);
            this.btnConsultarServicios.TabIndex = 1;
            this.btnConsultarServicios.Text = "Consultar Servicios";
            this.btnConsultarServicios.UseVisualStyleBackColor = true;
            this.btnConsultarServicios.Click += new System.EventHandler(this.btnConsultarServicios_Click);
            // 
            // dgvServicios
            // 
            this.dgvServicios.AllowUserToAddRows = false;
            this.dgvServicios.AllowUserToDeleteRows = false;
            this.dgvServicios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvServicios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServicios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvServicios.Location = new System.Drawing.Point(0, 140);
            this.dgvServicios.Name = "dgvServicios";
            this.dgvServicios.ReadOnly = true;
            this.dgvServicios.RowHeadersWidth = 51;
            this.dgvServicios.RowTemplate.Height = 24;
            this.dgvServicios.Size = new System.Drawing.Size(800, 310);
            this.dgvServicios.TabIndex = 1;
            // 
            // FrmServiciosAdicionales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvServicios);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmServiciosAdicionales";
            this.Text = "Servicios Adicionales";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmServiciosAdicionales_Load);
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelMain.PerformLayout();
            this.flowLayoutPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicios)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Label lblNino;
        private System.Windows.Forms.ComboBox cmbNino;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.ComboBox cmbServicio;
        private System.Windows.Forms.Label lblFechaServicio;
        private System.Windows.Forms.DateTimePicker dtpFechaServicio;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
        private System.Windows.Forms.Button btnRegistrarServicio;
        private System.Windows.Forms.Button btnConsultarServicios;
        private System.Windows.Forms.DataGridView dgvServicios;
    }
}