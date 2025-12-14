namespace GuarderiaApp
{
    partial class FrmReportes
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
            this.lblMesAnho = new System.Windows.Forms.Label();
            this.cmbMesAnho = new System.Windows.Forms.ComboBox();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGenerarReporteFacturacion = new System.Windows.Forms.Button();
            this.btnGenerarReporteServicios = new System.Windows.Forms.Button();
            this.btnGenerarReporteVentas = new System.Windows.Forms.Button();
            this.dataGridViewReportes = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanelMain.SuspendLayout();
            this.flowLayoutPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReportes)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanelMain
            // 
            this.tableLayoutPanelMain.ColumnCount = 4;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanelMain.Controls.Add(this.lblMesAnho, 0, 0);
            this.tableLayoutPanelMain.Controls.Add(this.cmbMesAnho, 1, 0);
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
            // lblMesAnho
            // 
            this.lblMesAnho.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMesAnho.AutoSize = true;
            this.lblMesAnho.Location = new System.Drawing.Point(3, 12);
            this.lblMesAnho.Name = "lblMesAnho";
            this.lblMesAnho.Size = new System.Drawing.Size(64, 16);
            this.lblMesAnho.TabIndex = 0;
            this.lblMesAnho.Text = "Mes/Año:";
            // 
            // cmbMesAnho
            // 
            this.cmbMesAnho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbMesAnho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMesAnho.FormattingEnabled = true;
            this.cmbMesAnho.Location = new System.Drawing.Point(123, 3);
            this.cmbMesAnho.Name = "cmbMesAnho";
            this.cmbMesAnho.Size = new System.Drawing.Size(274, 24);
            this.cmbMesAnho.TabIndex = 1;
            // 
            // flowLayoutPanelButtons
            // 
            this.tableLayoutPanelMain.SetColumnSpan(this.flowLayoutPanelButtons, 4);
            this.flowLayoutPanelButtons.Controls.Add(this.btnGenerarReporteFacturacion);
            this.flowLayoutPanelButtons.Controls.Add(this.btnGenerarReporteServicios);
            this.flowLayoutPanelButtons.Controls.Add(this.btnGenerarReporteVentas);
            this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelButtons.Location = new System.Drawing.Point(3, 43);
            this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            this.flowLayoutPanelButtons.Size = new System.Drawing.Size(794, 34);
            this.flowLayoutPanelButtons.TabIndex = 2;
            // 
            // btnGenerarReporteFacturacion
            // 
            this.btnGenerarReporteFacturacion.Location = new System.Drawing.Point(3, 3);
            this.btnGenerarReporteFacturacion.Name = "btnGenerarReporteFacturacion";
            this.btnGenerarReporteFacturacion.Size = new System.Drawing.Size(220, 30);
            this.btnGenerarReporteFacturacion.TabIndex = 0;
            this.btnGenerarReporteFacturacion.Text = "Reporte Facturación";
            this.btnGenerarReporteFacturacion.UseVisualStyleBackColor = true;
            // 
            // btnGenerarReporteServicios
            // 
            this.btnGenerarReporteServicios.Location = new System.Drawing.Point(229, 3);
            this.btnGenerarReporteServicios.Name = "btnGenerarReporteServicios";
            this.btnGenerarReporteServicios.Size = new System.Drawing.Size(220, 30);
            this.btnGenerarReporteServicios.TabIndex = 1;
            this.btnGenerarReporteServicios.Text = "Reporte Servicios Adicionales";
            this.btnGenerarReporteServicios.UseVisualStyleBackColor = true;
            // 
            // btnGenerarReporteVentas
            // 
            this.btnGenerarReporteVentas.Location = new System.Drawing.Point(455, 3);
            this.btnGenerarReporteVentas.Name = "btnGenerarReporteVentas";
            this.btnGenerarReporteVentas.Size = new System.Drawing.Size(220, 30);
            this.btnGenerarReporteVentas.TabIndex = 2;
            this.btnGenerarReporteVentas.Text = "Reporte Ventas/Lavandería";
            this.btnGenerarReporteVentas.UseVisualStyleBackColor = true;
            // 
            // dataGridViewReportes
            // 
            this.dataGridViewReportes.AllowUserToAddRows = false;
            this.dataGridViewReportes.AllowUserToDeleteRows = false;
            this.dataGridViewReportes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewReportes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReportes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewReportes.Location = new System.Drawing.Point(0, 80);
            this.dataGridViewReportes.Name = "dataGridViewReportes";
            this.dataGridViewReportes.ReadOnly = true;
            this.dataGridViewReportes.RowHeadersWidth = 51;
            this.dataGridViewReportes.RowTemplate.Height = 24;
            this.dataGridViewReportes.Size = new System.Drawing.Size(800, 370);
            this.dataGridViewReportes.TabIndex = 3;
            // 
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridViewReportes);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmReportes";
            this.Text = "Generación de Reportes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmReportes_Load);
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelMain.PerformLayout();
            this.flowLayoutPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReportes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Label lblMesAnho;
        private System.Windows.Forms.ComboBox cmbMesAnho;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
        private System.Windows.Forms.Button btnGenerarReporteFacturacion;
        private System.Windows.Forms.Button btnGenerarReporteServicios;
        private System.Windows.Forms.Button btnGenerarReporteVentas;
        private System.Windows.Forms.DataGridView dataGridViewReportes;
    }
}