namespace GuarderiaApp
{
    partial class FrmPagoServicios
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
            this.lblMonto = new System.Windows.Forms.Label();
            this.txtMontoPagar = new System.Windows.Forms.TextBox();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCalcularMonto = new System.Windows.Forms.Button();
            this.btnRealizarPago = new System.Windows.Forms.Button();
            this.btnCargarPagos = new System.Windows.Forms.Button();
            this.dataGridViewPagos = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanelMain.SuspendLayout();
            this.flowLayoutPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPagos)).BeginInit();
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
            this.tableLayoutPanelMain.Controls.Add(this.lblMonto, 0, 1);
            this.tableLayoutPanelMain.Controls.Add(this.txtMontoPagar, 1, 1);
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
            // lblMonto
            // 
            this.lblMonto.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMonto.AutoSize = true;
            this.lblMonto.Location = new System.Drawing.Point(3, 52);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(47, 16);
            this.lblMonto.TabIndex = 4;
            this.lblMonto.Text = "Monto:";
            // 
            // txtMontoPagar
            // 
            this.txtMontoPagar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMontoPagar.Location = new System.Drawing.Point(123, 43);
            this.txtMontoPagar.Name = "txtMontoPagar";
            this.txtMontoPagar.ReadOnly = true;
            this.txtMontoPagar.Size = new System.Drawing.Size(274, 22);
            this.txtMontoPagar.TabIndex = 5;
            // 
            // flowLayoutPanelButtons
            // 
            this.tableLayoutPanelMain.SetColumnSpan(this.flowLayoutPanelButtons, 4);
            this.flowLayoutPanelButtons.Controls.Add(this.btnCalcularMonto);
            this.flowLayoutPanelButtons.Controls.Add(this.btnRealizarPago);
            this.flowLayoutPanelButtons.Controls.Add(this.btnCargarPagos);
            this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelButtons.Location = new System.Drawing.Point(3, 83);
            this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            this.flowLayoutPanelButtons.Size = new System.Drawing.Size(794, 1);
            this.flowLayoutPanelButtons.TabIndex = 6;
            // 
            // btnCalcularMonto
            // 
            this.btnCalcularMonto.Location = new System.Drawing.Point(3, 3);
            this.btnCalcularMonto.Name = "btnCalcularMonto";
            this.btnCalcularMonto.Size = new System.Drawing.Size(140, 30);
            this.btnCalcularMonto.TabIndex = 0;
            this.btnCalcularMonto.Text = "Calcular Monto";
            this.btnCalcularMonto.UseVisualStyleBackColor = true;
            // 
            // btnRealizarPago
            // 
            this.btnRealizarPago.Location = new System.Drawing.Point(149, 3);
            this.btnRealizarPago.Name = "btnRealizarPago";
            this.btnRealizarPago.Size = new System.Drawing.Size(140, 30);
            this.btnRealizarPago.TabIndex = 1;
            this.btnRealizarPago.Text = "Realizar Pago";
            this.btnRealizarPago.UseVisualStyleBackColor = true;
            // 
            // btnCargarPagos
            // 
            this.btnCargarPagos.Location = new System.Drawing.Point(295, 3);
            this.btnCargarPagos.Name = "btnCargarPagos";
            this.btnCargarPagos.Size = new System.Drawing.Size(140, 30);
            this.btnCargarPagos.TabIndex = 2;
            this.btnCargarPagos.Text = "Cargar Pagos";
            this.btnCargarPagos.UseVisualStyleBackColor = true;
            // 
            // dataGridViewPagos
            // 
            this.dataGridViewPagos.AllowUserToAddRows = false;
            this.dataGridViewPagos.AllowUserToDeleteRows = false;
            this.dataGridViewPagos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPagos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPagos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPagos.Location = new System.Drawing.Point(0, 80);
            this.dataGridViewPagos.Name = "dataGridViewPagos";
            this.dataGridViewPagos.ReadOnly = true;
            this.dataGridViewPagos.RowHeadersWidth = 51;
            this.dataGridViewPagos.RowTemplate.Height = 24;
            this.dataGridViewPagos.Size = new System.Drawing.Size(800, 370);
            this.dataGridViewPagos.TabIndex = 7;
            // 
            // FrmPagoServicios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridViewPagos);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmPagoServicios";
            this.Text = "Gestión de Pagos";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmPagoServicios_Load);
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelMain.PerformLayout();
            this.flowLayoutPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPagos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Label lblNino;
        private System.Windows.Forms.ComboBox cmbNino;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.ComboBox cmbServicio;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMontoPagar;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
        private System.Windows.Forms.Button btnCalcularMonto;
        private System.Windows.Forms.Button btnRealizarPago;
        private System.Windows.Forms.Button btnCargarPagos;
        private System.Windows.Forms.DataGridView dataGridViewPagos;
    }
}