namespace MundoAnimal.Forms
{
    partial class frmConsultas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnVolver = new Button();
            pnlDatos = new Panel();
            pnlDatosInterior = new Panel();
            lblId = new Label();
            txtId = new TextBox();
            lblMascota = new Label();
            cmbMascota = new ComboBox();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            lblDiagnostico = new Label();
            txtDiagnostico = new TextBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblVeterinario = new Label();
            cmbVeterinario = new ComboBox();
            lblTratamiento = new Label();
            txtTratamiento = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            lblTituloDatos = new Label();
            pnlLista = new Panel();
            pnlListaInterior = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            dgvLista = new DataGridView();
            colListaID = new DataGridViewTextBoxColumn();
            colListaFecha = new DataGridViewTextBoxColumn();
            colListaMascota = new DataGridViewTextBoxColumn();
            colListaMotivo = new DataGridViewTextBoxColumn();
            colListaVeterinario = new DataGridViewTextBoxColumn();
            lblTituloLista = new Label();
            pnlDatos.SuspendLayout();
            pnlDatosInterior.SuspendLayout();
            pnlLista.SuspendLayout();
            pnlListaInterior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLista).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(0, 77, 43);
            lblTitulo.Location = new Point(34, 17);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(265, 70);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Consultas";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 12F);
            lblSubtitulo.ForeColor = Color.FromArgb(20, 37, 28);
            lblSubtitulo.Location = new Point(37, 103);
            lblSubtitulo.Margin = new Padding(4, 0, 4, 0);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(505, 32);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Registro y control de las consultas veterinarias";
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.BackColor = Color.FromArgb(0, 77, 43);
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(1223, 37);
            btnVolver.Margin = new Padding(4, 5, 4, 5);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(243, 67);
            btnVolver.TabIndex = 9;
            btnVolver.Text = "Volver al Inicio";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // pnlDatos
            // 
            pnlDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDatos.BackColor = Color.FromArgb(0, 140, 69);
            pnlDatos.Controls.Add(pnlDatosInterior);
            pnlDatos.Location = new Point(34, 167);
            pnlDatos.Margin = new Padding(4, 5, 4, 5);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Padding = new Padding(1, 2, 1, 2);
            pnlDatos.Size = new Size(1431, 560);
            pnlDatos.TabIndex = 2;
            // 
            // pnlDatosInterior
            // 
            pnlDatosInterior.BackColor = Color.White;
            pnlDatosInterior.Controls.Add(lblId);
            pnlDatosInterior.Controls.Add(txtId);
            pnlDatosInterior.Controls.Add(lblMascota);
            pnlDatosInterior.Controls.Add(cmbMascota);
            pnlDatosInterior.Controls.Add(lblMotivo);
            pnlDatosInterior.Controls.Add(txtMotivo);
            pnlDatosInterior.Controls.Add(lblDiagnostico);
            pnlDatosInterior.Controls.Add(txtDiagnostico);
            pnlDatosInterior.Controls.Add(lblFecha);
            pnlDatosInterior.Controls.Add(dtpFecha);
            pnlDatosInterior.Controls.Add(lblVeterinario);
            pnlDatosInterior.Controls.Add(cmbVeterinario);
            pnlDatosInterior.Controls.Add(lblTratamiento);
            pnlDatosInterior.Controls.Add(txtTratamiento);
            pnlDatosInterior.Controls.Add(btnNuevo);
            pnlDatosInterior.Controls.Add(btnGuardar);
            pnlDatosInterior.Controls.Add(btnEditar);
            pnlDatosInterior.Controls.Add(btnEliminar);
            pnlDatosInterior.Controls.Add(btnLimpiar);
            pnlDatosInterior.Controls.Add(lblTituloDatos);
            pnlDatosInterior.Dock = DockStyle.Fill;
            pnlDatosInterior.Location = new Point(1, 2);
            pnlDatosInterior.Margin = new Padding(4, 5, 4, 5);
            pnlDatosInterior.Name = "pnlDatosInterior";
            pnlDatosInterior.Size = new Size(1429, 556);
            pnlDatosInterior.TabIndex = 0;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 10.5F);
            lblId.ForeColor = Color.FromArgb(20, 37, 28);
            lblId.Location = new Point(29, 90);
            lblId.Margin = new Padding(4, 0, 4, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(39, 30);
            lblId.TabIndex = 0;
            lblId.Text = "ID:";
            // 
            // txtId
            // 
            txtId.BackColor = Color.FromArgb(217, 224, 228);
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Font = new Font("Segoe UI", 10.5F);
            txtId.Location = new Point(200, 83);
            txtId.Margin = new Padding(4, 5, 4, 5);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(171, 35);
            txtId.TabIndex = 1;
            txtId.TabStop = false;
            // 
            // lblMascota
            // 
            lblMascota.AutoSize = true;
            lblMascota.Font = new Font("Segoe UI", 10.5F);
            lblMascota.ForeColor = Color.FromArgb(20, 37, 28);
            lblMascota.Location = new Point(29, 167);
            lblMascota.Margin = new Padding(4, 0, 4, 0);
            lblMascota.Name = "lblMascota";
            lblMascota.Size = new Size(97, 30);
            lblMascota.TabIndex = 2;
            lblMascota.Text = "Mascota:";
            // 
            // cmbMascota
            // 
            cmbMascota.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMascota.Font = new Font("Segoe UI", 10.5F);
            cmbMascota.FormattingEnabled = true;
            cmbMascota.Location = new Point(200, 160);
            cmbMascota.Margin = new Padding(4, 5, 4, 5);
            cmbMascota.Name = "cmbMascota";
            cmbMascota.Size = new Size(484, 38);
            cmbMascota.TabIndex = 3;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Font = new Font("Segoe UI", 10.5F);
            lblMotivo.ForeColor = Color.FromArgb(20, 37, 28);
            lblMotivo.Location = new Point(29, 243);
            lblMotivo.Margin = new Padding(4, 0, 4, 0);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(83, 30);
            lblMotivo.TabIndex = 4;
            lblMotivo.Text = "Motivo:";
            // 
            // txtMotivo
            // 
            txtMotivo.BorderStyle = BorderStyle.FixedSingle;
            txtMotivo.Font = new Font("Segoe UI", 10.5F);
            txtMotivo.Location = new Point(200, 237);
            txtMotivo.Margin = new Padding(4, 5, 4, 5);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(485, 35);
            txtMotivo.TabIndex = 5;
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.AutoSize = true;
            lblDiagnostico.Font = new Font("Segoe UI", 10.5F);
            lblDiagnostico.ForeColor = Color.FromArgb(20, 37, 28);
            lblDiagnostico.Location = new Point(29, 320);
            lblDiagnostico.Margin = new Padding(4, 0, 4, 0);
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.Size = new Size(128, 30);
            lblDiagnostico.TabIndex = 6;
            lblDiagnostico.Text = "Diagnóstico:";
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.BorderStyle = BorderStyle.FixedSingle;
            txtDiagnostico.Font = new Font("Segoe UI", 10.5F);
            txtDiagnostico.Location = new Point(200, 313);
            txtDiagnostico.Margin = new Padding(4, 5, 4, 5);
            txtDiagnostico.Multiline = true;
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.ScrollBars = ScrollBars.Vertical;
            txtDiagnostico.Size = new Size(485, 120);
            txtDiagnostico.TabIndex = 7;
            // 
            // lblFecha
            // 
            lblFecha.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 10.5F);
            lblFecha.ForeColor = Color.FromArgb(20, 37, 28);
            lblFecha.Location = new Point(729, 90);
            lblFecha.Margin = new Padding(4, 0, 4, 0);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(72, 30);
            lblFecha.TabIndex = 8;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Font = new Font("Segoe UI", 10.5F);
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(914, 83);
            dtpFecha.Margin = new Padding(4, 5, 4, 5);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(484, 35);
            dtpFecha.TabIndex = 9;
            // 
            // lblVeterinario
            // 
            lblVeterinario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVeterinario.AutoSize = true;
            lblVeterinario.Font = new Font("Segoe UI", 10.5F);
            lblVeterinario.ForeColor = Color.FromArgb(20, 37, 28);
            lblVeterinario.Location = new Point(729, 167);
            lblVeterinario.Margin = new Padding(4, 0, 4, 0);
            lblVeterinario.Name = "lblVeterinario";
            lblVeterinario.Size = new Size(118, 30);
            lblVeterinario.TabIndex = 10;
            lblVeterinario.Text = "Veterinario:";
            // 
            // cmbVeterinario
            // 
            cmbVeterinario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbVeterinario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVeterinario.Font = new Font("Segoe UI", 10.5F);
            cmbVeterinario.FormattingEnabled = true;
            cmbVeterinario.Location = new Point(914, 160);
            cmbVeterinario.Margin = new Padding(4, 5, 4, 5);
            cmbVeterinario.Name = "cmbVeterinario";
            cmbVeterinario.Size = new Size(484, 38);
            cmbVeterinario.TabIndex = 11;
            // 
            // lblTratamiento
            // 
            lblTratamiento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTratamiento.AutoSize = true;
            lblTratamiento.Font = new Font("Segoe UI", 10.5F);
            lblTratamiento.ForeColor = Color.FromArgb(20, 37, 28);
            lblTratamiento.Location = new Point(729, 243);
            lblTratamiento.Margin = new Padding(4, 0, 4, 0);
            lblTratamiento.Name = "lblTratamiento";
            lblTratamiento.Size = new Size(128, 30);
            lblTratamiento.TabIndex = 12;
            lblTratamiento.Text = "Tratamiento:";
            // 
            // txtTratamiento
            // 
            txtTratamiento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTratamiento.BorderStyle = BorderStyle.FixedSingle;
            txtTratamiento.Font = new Font("Segoe UI", 10.5F);
            txtTratamiento.Location = new Point(914, 237);
            txtTratamiento.Margin = new Padding(4, 5, 4, 5);
            txtTratamiento.Multiline = true;
            txtTratamiento.Name = "txtTratamiento";
            txtTratamiento.ScrollBars = ScrollBars.Vertical;
            txtTratamiento.Size = new Size(485, 197);
            txtTratamiento.TabIndex = 13;
            // 
            // btnNuevo
            // 
            btnNuevo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNuevo.BackColor = Color.FromArgb(0, 77, 43);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(582, 466);
            btnNuevo.Margin = new Padding(4, 5, 4, 5);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(157, 67);
            btnNuevo.TabIndex = 14;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGuardar.BackColor = Color.FromArgb(0, 140, 69);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(747, 466);
            btnGuardar.Margin = new Padding(4, 5, 4, 5);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(157, 67);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditar.BackColor = Color.FromArgb(0, 140, 69);
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(914, 466);
            btnEditar.Margin = new Padding(4, 5, 4, 5);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(157, 67);
            btnEditar.TabIndex = 16;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEliminar.BackColor = Color.FromArgb(0, 140, 69);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(1091, 466);
            btnEliminar.Margin = new Padding(4, 5, 4, 5);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(157, 67);
            btnEliminar.TabIndex = 17;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLimpiar.BackColor = Color.FromArgb(0, 140, 69);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(1257, 466);
            btnLimpiar.Margin = new Padding(4, 5, 4, 5);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(157, 67);
            btnLimpiar.TabIndex = 18;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblTituloDatos
            // 
            lblTituloDatos.BackColor = Color.FromArgb(201, 242, 211);
            lblTituloDatos.Dock = DockStyle.Top;
            lblTituloDatos.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTituloDatos.ForeColor = Color.FromArgb(0, 77, 43);
            lblTituloDatos.Location = new Point(0, 0);
            lblTituloDatos.Margin = new Padding(4, 0, 4, 0);
            lblTituloDatos.Name = "lblTituloDatos";
            lblTituloDatos.Padding = new Padding(17, 0, 0, 0);
            lblTituloDatos.Size = new Size(1429, 63);
            lblTituloDatos.TabIndex = 19;
            lblTituloDatos.Text = "Datos de la Consulta";
            lblTituloDatos.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLista
            // 
            pnlLista.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlLista.BackColor = Color.FromArgb(0, 140, 69);
            pnlLista.Controls.Add(pnlListaInterior);
            pnlLista.Location = new Point(34, 753);
            pnlLista.Margin = new Padding(4, 5, 4, 5);
            pnlLista.Name = "pnlLista";
            pnlLista.Padding = new Padding(1, 2, 1, 2);
            pnlLista.Size = new Size(1431, 447);
            pnlLista.TabIndex = 3;
            // 
            // pnlListaInterior
            // 
            pnlListaInterior.BackColor = Color.White;
            pnlListaInterior.Controls.Add(lblBuscar);
            pnlListaInterior.Controls.Add(txtBuscar);
            pnlListaInterior.Controls.Add(dgvLista);
            pnlListaInterior.Controls.Add(lblTituloLista);
            pnlListaInterior.Dock = DockStyle.Fill;
            pnlListaInterior.Location = new Point(1, 2);
            pnlListaInterior.Margin = new Padding(4, 5, 4, 5);
            pnlListaInterior.Name = "pnlListaInterior";
            pnlListaInterior.Size = new Size(1429, 443);
            pnlListaInterior.TabIndex = 0;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10.5F);
            lblBuscar.ForeColor = Color.FromArgb(20, 37, 28);
            lblBuscar.Location = new Point(17, 88);
            lblBuscar.Margin = new Padding(4, 0, 4, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(79, 30);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 10.5F);
            txtBuscar.Location = new Point(114, 83);
            txtBuscar.Margin = new Padding(4, 5, 4, 5);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por mascota, motivo o veterinario...";
            txtBuscar.Size = new Size(685, 35);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvLista
            // 
            dgvLista.AllowUserToAddRows = false;
            dgvLista.AllowUserToDeleteRows = false;
            dgvLista.AllowUserToResizeRows = false;
            dgvLista.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLista.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLista.BackgroundColor = Color.White;
            dgvLista.BorderStyle = BorderStyle.None;
            dgvLista.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLista.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(201, 242, 211);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(20, 37, 28);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(201, 242, 211);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(20, 37, 28);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvLista.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvLista.ColumnHeadersHeight = 38;
            dgvLista.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLista.Columns.AddRange(new DataGridViewColumn[] { colListaID, colListaFecha, colListaMascota, colListaMotivo, colListaVeterinario });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(20, 37, 28);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(201, 242, 211);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(20, 37, 28);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvLista.DefaultCellStyle = dataGridViewCellStyle2;
            dgvLista.EnableHeadersVisualStyles = false;
            dgvLista.GridColor = Color.FromArgb(217, 224, 228);
            dgvLista.Location = new Point(14, 147);
            dgvLista.Margin = new Padding(4, 5, 4, 5);
            dgvLista.MultiSelect = false;
            dgvLista.Name = "dgvLista";
            dgvLista.ReadOnly = true;
            dgvLista.RowHeadersVisible = false;
            dgvLista.RowHeadersWidth = 62;
            dgvLista.RowTemplate.Height = 34;
            dgvLista.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLista.Size = new Size(1400, 280);
            dgvLista.TabIndex = 2;
            dgvLista.CellClick += dgvLista_CellClick;
            // 
            // colListaID
            // 
            colListaID.HeaderText = "ID";
            colListaID.MinimumWidth = 8;
            colListaID.Name = "colListaID";
            colListaID.ReadOnly = true;
            // 
            // colListaFecha
            // 
            colListaFecha.HeaderText = "Fecha";
            colListaFecha.MinimumWidth = 8;
            colListaFecha.Name = "colListaFecha";
            colListaFecha.ReadOnly = true;
            // 
            // colListaMascota
            // 
            colListaMascota.HeaderText = "Mascota";
            colListaMascota.MinimumWidth = 8;
            colListaMascota.Name = "colListaMascota";
            colListaMascota.ReadOnly = true;
            // 
            // colListaMotivo
            // 
            colListaMotivo.HeaderText = "Motivo";
            colListaMotivo.MinimumWidth = 8;
            colListaMotivo.Name = "colListaMotivo";
            colListaMotivo.ReadOnly = true;
            // 
            // colListaVeterinario
            // 
            colListaVeterinario.HeaderText = "Veterinario";
            colListaVeterinario.MinimumWidth = 8;
            colListaVeterinario.Name = "colListaVeterinario";
            colListaVeterinario.ReadOnly = true;
            // 
            // lblTituloLista
            // 
            lblTituloLista.BackColor = Color.FromArgb(0, 77, 43);
            lblTituloLista.Dock = DockStyle.Top;
            lblTituloLista.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTituloLista.ForeColor = Color.White;
            lblTituloLista.Location = new Point(0, 0);
            lblTituloLista.Margin = new Padding(4, 0, 4, 0);
            lblTituloLista.Name = "lblTituloLista";
            lblTituloLista.Padding = new Padding(17, 0, 0, 0);
            lblTituloLista.Size = new Size(1429, 63);
            lblTituloLista.TabIndex = 3;
            lblTituloLista.Text = "Lista de Consultas";
            lblTituloLista.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmConsultas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1500, 1233);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(btnVolver);
            Controls.Add(pnlDatos);
            Controls.Add(pnlLista);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmConsultas";
            Text = "Consultas";
            Load += frmConsultas_Load;
            pnlDatos.ResumeLayout(false);
            pnlDatosInterior.ResumeLayout(false);
            pnlDatosInterior.PerformLayout();
            pnlLista.ResumeLayout(false);
            pnlListaInterior.ResumeLayout(false);
            pnlListaInterior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLista).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Panel pnlDatos;
        private System.Windows.Forms.Panel pnlDatosInterior;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblMascota;
        private System.Windows.Forms.ComboBox cmbMascota;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Label lblDiagnostico;
        private System.Windows.Forms.TextBox txtDiagnostico;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblVeterinario;
        private System.Windows.Forms.ComboBox cmbVeterinario;
        private System.Windows.Forms.Label lblTratamiento;
        private System.Windows.Forms.TextBox txtTratamiento;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.Panel pnlListaInterior;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvLista;
        private System.Windows.Forms.Label lblTituloLista;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListaID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListaFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListaMascota;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListaMotivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListaVeterinario;
    }
}
