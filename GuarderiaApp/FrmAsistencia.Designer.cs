namespace GuarderiaApp
{
    partial class FrmAsistencia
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
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblAsistencia = new System.Windows.Forms.Label();
            this.panelAsistencia = new System.Windows.Forms.FlowLayoutPanel();
            this.rbPresente = new System.Windows.Forms.RadioButton();
            this.rbAusente = new System.Windows.Forms.RadioButton();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.lblMenu = new System.Windows.Forms.Label();
            this.cmbMenu = new System.Windows.Forms.ComboBox();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnCargarAsistencias = new System.Windows.Forms.Button();
            this.dgvAsistencias = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanelMain.SuspendLayout();
            this.panelAsistencia.SuspendLayout();
            this.flowLayoutPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsistencias)).BeginInit();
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
            this.tableLayoutPanelMain.Controls.Add(this.lblFecha, 2, 0);
            this.tableLayoutPanelMain.Controls.Add(this.dtpFecha, 3, 0);
            this.tableLayoutPanelMain.Controls.Add(this.lblAsistencia, 0, 1);
            this.tableLayoutPanelMain.Controls.Add(this.panelAsistencia, 1, 1);
            this.tableLayoutPanelMain.Controls.Add(this.lblObservaciones, 0, 2);
            this.tableLayoutPanelMain.Controls.Add(this.txtObservaciones, 1, 2);
            this.tableLayoutPanelMain.Controls.Add(this.lblMenu, 2, 2);
            this.tableLayoutPanelMain.Controls.Add(this.cmbMenu, 3, 2);
            this.tableLayoutPanelMain.Controls.Add(this.flowLayoutPanelButtons, 0, 3);
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            this.tableLayoutPanelMain.RowCount = 4;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(1398, 160);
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
            this.cmbNino.Location = new System.Drawing.Point(212, 3);
            this.cmbNino.Name = "cmbNino";
            this.cmbNino.Size = new System.Drawing.Size(483, 24);
            this.cmbNino.TabIndex = 1;
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(701, 12);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(48, 16);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(910, 3);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(485, 22);
            this.dtpFecha.TabIndex = 3;
            // 
            // lblAsistencia
            // 
            this.lblAsistencia.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAsistencia.AutoSize = true;
            this.lblAsistencia.Location = new System.Drawing.Point(3, 52);
            this.lblAsistencia.Name = "lblAsistencia";
            this.lblAsistencia.Size = new System.Drawing.Size(72, 16);
            this.lblAsistencia.TabIndex = 4;
            this.lblAsistencia.Text = "Asistencia:";
            // 
            // panelAsistencia
            // 
            this.panelAsistencia.Controls.Add(this.rbPresente);
            this.panelAsistencia.Controls.Add(this.rbAusente);
            this.panelAsistencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAsistencia.Location = new System.Drawing.Point(212, 43);
            this.panelAsistencia.Name = "panelAsistencia";
            this.panelAsistencia.Size = new System.Drawing.Size(483, 34);
            this.panelAsistencia.TabIndex = 5;
            // 
            // rbPresente
            // 
            this.rbPresente.AutoSize = true;
            this.rbPresente.Location = new System.Drawing.Point(3, 3);
            this.rbPresente.Name = "rbPresente";
            this.rbPresente.Size = new System.Drawing.Size(82, 20);
            this.rbPresente.TabIndex = 0;
            this.rbPresente.TabStop = true;
            this.rbPresente.Text = "Presente";
            this.rbPresente.UseVisualStyleBackColor = true;
            // 
            // rbAusente
            // 
            this.rbAusente.AutoSize = true;
            this.rbAusente.Location = new System.Drawing.Point(91, 3);
            this.rbAusente.Name = "rbAusente";
            this.rbAusente.Size = new System.Drawing.Size(77, 20);
            this.rbAusente.TabIndex = 1;
            this.rbAusente.TabStop = true;
            this.rbAusente.Text = "Ausente";
            this.rbAusente.UseVisualStyleBackColor = true;
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(3, 102);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(102, 16);
            this.lblObservaciones.TabIndex = 6;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtObservaciones.Location = new System.Drawing.Point(212, 83);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(483, 54);
            this.txtObservaciones.TabIndex = 7;
            // 
            // lblMenu
            // 
            this.lblMenu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMenu.AutoSize = true;
            this.lblMenu.Location = new System.Drawing.Point(701, 102);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(43, 16);
            this.lblMenu.TabIndex = 8;
            this.lblMenu.Text = "Menú:";
            // 
            // cmbMenu
            // 
            this.cmbMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMenu.FormattingEnabled = true;
            this.cmbMenu.Location = new System.Drawing.Point(910, 83);
            this.cmbMenu.Name = "cmbMenu";
            this.cmbMenu.Size = new System.Drawing.Size(485, 24);
            this.cmbMenu.TabIndex = 9;
            // 
            // flowLayoutPanelButtons
            // 
            this.tableLayoutPanelMain.SetColumnSpan(this.flowLayoutPanelButtons, 4);
            this.flowLayoutPanelButtons.Controls.Add(this.btnRegistrar);
            this.flowLayoutPanelButtons.Controls.Add(this.btnCargarAsistencias);
            this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelButtons.Location = new System.Drawing.Point(3, 143);
            this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            this.flowLayoutPanelButtons.Size = new System.Drawing.Size(1392, 14);
            this.flowLayoutPanelButtons.TabIndex = 10;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(3, 3);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(100, 30);
            this.btnRegistrar.TabIndex = 0;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnCargarAsistencias
            // 
            this.btnCargarAsistencias.Location = new System.Drawing.Point(109, 3);
            this.btnCargarAsistencias.Name = "btnCargarAsistencias";
            this.btnCargarAsistencias.Size = new System.Drawing.Size(140, 30);
            this.btnCargarAsistencias.TabIndex = 1;
            this.btnCargarAsistencias.Text = "Cargar Asistencias";
            this.btnCargarAsistencias.UseVisualStyleBackColor = true;
            this.btnCargarAsistencias.Click += new System.EventHandler(this.btnCargarAsistencias_Click_1);
            // 
            // dgvAsistencias
            // 
            this.dgvAsistencias.AllowUserToAddRows = false;
            this.dgvAsistencias.AllowUserToDeleteRows = false;
            this.dgvAsistencias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAsistencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAsistencias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAsistencias.Location = new System.Drawing.Point(0, 160);
            this.dgvAsistencias.Name = "dgvAsistencias";
            this.dgvAsistencias.ReadOnly = true;
            this.dgvAsistencias.RowHeadersWidth = 51;
            this.dgvAsistencias.RowTemplate.Height = 24;
            this.dgvAsistencias.Size = new System.Drawing.Size(1398, 370);
            this.dgvAsistencias.TabIndex = 1;
            this.dgvAsistencias.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAsistencias_CellContentClick);
            // 
            // FrmAsistencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1398, 530);
            this.Controls.Add(this.dgvAsistencias);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmAsistencia";
            this.Text = "Registro de Asistencia";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmAsistencia_Load);
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelMain.PerformLayout();
            this.panelAsistencia.ResumeLayout(false);
            this.panelAsistencia.PerformLayout();
            this.flowLayoutPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsistencias)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Label lblNino;
        private System.Windows.Forms.ComboBox cmbNino;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblAsistencia;
        private System.Windows.Forms.FlowLayoutPanel panelAsistencia;
        private System.Windows.Forms.RadioButton rbPresente;
        private System.Windows.Forms.RadioButton rbAusente;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.ComboBox cmbMenu;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnCargarAsistencias;
        private System.Windows.Forms.DataGridView dgvAsistencias;
    }
}