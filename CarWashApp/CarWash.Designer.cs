namespace CarWashApp
{
    partial class CarWash
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnRegistrar = new Button();
            cmbLavador = new ComboBox();
            label4 = new Label();
            chkLavadoCompleto = new CheckBox();
            cmbTipoVehiculo = new ComboBox();
            label3 = new Label();
            txtPlaca = new TextBox();
            label2 = new Label();
            txtCliente = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnAvanzarEstado = new Button();
            btnCobrar = new Button();
            dgvTurnos = new DataGridView();
            cmbFiltroEstado = new ComboBox();
            label6 = new Label();
            txtBuscarPlaca = new TextBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            btnCancelarExport = new Button();
            btnExportar = new Button();
            prgExportar = new ProgressBar();
            txtReporte = new TextBox();
            lstHistorialEventos = new ListBox();
            label7 = new Label();
            lblUltimoAviso = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRegistrar);
            groupBox1.Controls.Add(cmbLavador);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(chkLavadoCompleto);
            groupBox1.Controls.Add(cmbTipoVehiculo);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtPlaca);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtCliente);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(33, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(332, 379);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registro de Nuevo Turno";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(128, 255, 128);
            btnRegistrar.Location = new Point(18, 327);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(298, 35);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar Turno";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cmbLavador
            // 
            cmbLavador.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLavador.FormattingEnabled = true;
            cmbLavador.Location = new Point(18, 290);
            cmbLavador.Name = "cmbLavador";
            cmbLavador.Size = new Size(298, 28);
            cmbLavador.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 261);
            label4.Name = "label4";
            label4.Size = new Size(132, 20);
            label4.TabIndex = 6;
            label4.Text = "Lavador Asignado:";
            // 
            // chkLavadoCompleto
            // 
            chkLavadoCompleto.AutoSize = true;
            chkLavadoCompleto.Location = new Point(18, 228);
            chkLavadoCompleto.Name = "chkLavadoCompleto";
            chkLavadoCompleto.Size = new Size(263, 24);
            chkLavadoCompleto.TabIndex = 5;
            chkLavadoCompleto.Text = "Lavado Completo con Cera (+RD$)";
            chkLavadoCompleto.UseVisualStyleBackColor = true;
            // 
            // cmbTipoVehiculo
            // 
            cmbTipoVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoVehiculo.FormattingEnabled = true;
            cmbTipoVehiculo.Location = new Point(18, 191);
            cmbTipoVehiculo.Name = "cmbTipoVehiculo";
            cmbTipoVehiculo.Size = new Size(298, 28);
            cmbTipoVehiculo.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 162);
            label3.Name = "label3";
            label3.Size = new Size(123, 20);
            label3.TabIndex = 4;
            label3.Text = "Tipo de Vehiculo:";
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(18, 126);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(298, 27);
            txtPlaca.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 97);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 2;
            label2.Text = "Placa:";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(18, 61);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(298, 27);
            txtCliente.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 32);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "Cliente:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnAvanzarEstado);
            groupBox2.Controls.Add(btnCobrar);
            groupBox2.Controls.Add(dgvTurnos);
            groupBox2.Controls.Add(cmbFiltroEstado);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtBuscarPlaca);
            groupBox2.Controls.Add(label5);
            groupBox2.Location = new Point(386, 39);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1002, 379);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Control de Turnos en Curso";
            // 
            // btnAvanzarEstado
            // 
            btnAvanzarEstado.Location = new Point(230, 327);
            btnAvanzarEstado.Name = "btnAvanzarEstado";
            btnAvanzarEstado.Size = new Size(455, 35);
            btnAvanzarEstado.TabIndex = 6;
            btnAvanzarEstado.Text = "Avanzar Estado (Pendiente -> En Proceso -> Completado)";
            btnAvanzarEstado.UseVisualStyleBackColor = true;
            btnAvanzarEstado.Click += btnAvanzarEstado_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.Cyan;
            btnCobrar.Location = new Point(703, 327);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(281, 35);
            btnCobrar.TabIndex = 5;
            btnCobrar.Text = "Cobrar Turno (Generar Recibo)";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // dgvTurnos
            // 
            dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Location = new Point(15, 75);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.ReadOnly = true;
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTurnos.Size = new Size(969, 243);
            dgvTurnos.TabIndex = 4;
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroEstado.FormattingEnabled = true;
            cmbFiltroEstado.Location = new Point(568, 29);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new Size(244, 28);
            cmbFiltroEstado.TabIndex = 3;
            cmbFiltroEstado.SelectedValueChanged += cmbFiltroEstado_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(436, 32);
            label6.Name = "label6";
            label6.Size = new Size(126, 20);
            label6.TabIndex = 2;
            label6.Text = "Filtrar por Estado:";
            // 
            // txtBuscarPlaca
            // 
            txtBuscarPlaca.Location = new Point(194, 29);
            txtBuscarPlaca.Name = "txtBuscarPlaca";
            txtBuscarPlaca.Size = new Size(216, 27);
            txtBuscarPlaca.TabIndex = 1;
            txtBuscarPlaca.TextChanged += txtBuscarPlaca_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 32);
            label5.Name = "label5";
            label5.Size = new Size(173, 20);
            label5.TabIndex = 0;
            label5.Text = "Buscar por Placa/Cliente:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(groupBox4);
            groupBox3.Controls.Add(lstHistorialEventos);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(lblUltimoAviso);
            groupBox3.Location = new Point(290, 434);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1098, 318);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Eventos del Sistema y Reportes";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnCancelarExport);
            groupBox4.Controls.Add(btnExportar);
            groupBox4.Controls.Add(prgExportar);
            groupBox4.Controls.Add(txtReporte);
            groupBox4.Location = new Point(497, 81);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(595, 220);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Reporte de Cierre de Caja";
            // 
            // btnCancelarExport
            // 
            btnCancelarExport.Enabled = false;
            btnCancelarExport.Location = new Point(481, 185);
            btnCancelarExport.Name = "btnCancelarExport";
            btnCancelarExport.Size = new Size(94, 29);
            btnCancelarExport.TabIndex = 3;
            btnCancelarExport.Text = "Cancelar";
            btnCancelarExport.UseVisualStyleBackColor = true;
            btnCancelarExport.Click += btnCancelarExport_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(314, 185);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(161, 29);
            btnExportar.TabIndex = 2;
            btnExportar.Text = "Exportar Cierre";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // prgExportar
            // 
            prgExportar.Location = new Point(15, 185);
            prgExportar.Name = "prgExportar";
            prgExportar.Size = new Size(281, 29);
            prgExportar.TabIndex = 1;
            // 
            // txtReporte
            // 
            txtReporte.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtReporte.Location = new Point(15, 36);
            txtReporte.Multiline = true;
            txtReporte.Name = "txtReporte";
            txtReporte.ReadOnly = true;
            txtReporte.ScrollBars = ScrollBars.Vertical;
            txtReporte.Size = new Size(560, 143);
            txtReporte.TabIndex = 0;
            // 
            // lstHistorialEventos
            // 
            lstHistorialEventos.FormattingEnabled = true;
            lstHistorialEventos.Location = new Point(15, 117);
            lstHistorialEventos.Name = "lstHistorialEventos";
            lstHistorialEventos.Size = new Size(463, 184);
            lstHistorialEventos.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 81);
            label7.Name = "label7";
            label7.Size = new Size(144, 20);
            label7.TabIndex = 1;
            label7.Text = "Historial de Eventos:";
            // 
            // lblUltimoAviso
            // 
            lblUltimoAviso.AutoSize = true;
            lblUltimoAviso.Location = new Point(15, 38);
            lblUltimoAviso.Name = "lblUltimoAviso";
            lblUltimoAviso.Size = new Size(97, 20);
            lblUltimoAviso.TabIndex = 0;
            lblUltimoAviso.Text = "Ultimo Aviso:";
            // 
            // CarWash
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 764);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "CarWash";
            Text = "CarWash";
            Load += CarWash_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private TextBox txtCliente;
        private Label label1;
        private Label label3;
        private TextBox txtPlaca;
        private ComboBox cmbTipoVehiculo;
        private Button btnRegistrar;
        private ComboBox cmbLavador;
        private Label label4;
        private CheckBox chkLavadoCompleto;
        private GroupBox groupBox2;
        private Label label5;
        private DataGridView dgvTurnos;
        private ComboBox cmbFiltroEstado;
        private Label label6;
        private TextBox txtBuscarPlaca;
        private Button btnAvanzarEstado;
        private Button btnCobrar;
        private GroupBox groupBox3;
        private Label lblUltimoAviso;
        private Label label7;
        private ListBox lstHistorialEventos;
        private GroupBox groupBox4;
        private TextBox txtReporte;
        private Button btnCancelarExport;
        private Button btnExportar;
        private ProgressBar prgExportar;
    }
}
