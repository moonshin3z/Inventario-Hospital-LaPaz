namespace Inventario_Hospital_La_Paz
{
    partial class consultaEquipo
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButtonUbicacion = new System.Windows.Forms.RadioButton();
            this.radioButtonEstado = new System.Windows.Forms.RadioButton();
            this.radioButtonNombreCPU = new System.Windows.Forms.RadioButton();
            this.radioButtonIPCPU = new System.Windows.Forms.RadioButton();
            this.radioButtonActivoFijo = new System.Windows.Forms.RadioButton();
            this.radioButtonTipoEquipo = new System.Windows.Forms.RadioButton();
            this.radioButtonSerie = new System.Windows.Forms.RadioButton();
            this.radioButtonFechaIngreso = new System.Windows.Forms.RadioButton();
            this.radioButtonModelo = new System.Windows.Forms.RadioButton();
            this.radioButtonUsuario = new System.Windows.Forms.RadioButton();
            this.radioButtonMarca = new System.Windows.Forms.RadioButton();
            this.radioButtonID = new System.Windows.Forms.RadioButton();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.consultaGeneralEquiposDataGridView = new System.Windows.Forms.DataGridView();
            this.idequipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombreusuarioDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fechaingresoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombretipoequipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombremarcaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcionequipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.modeloDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.serieDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activofijoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ipequipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombreequipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombreestadoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombreubicacionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.observacionesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.consultaGeneralEquiposBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bdInventarioHospitalLaPazDataSet = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSet();
            this.consultaGeneralEquiposBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.consultaGeneralEquiposTableAdapter1 = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.ConsultaGeneralEquiposTableAdapter();
            this.equipoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.equipoTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.equipoTableAdapter();
            this.tableAdapterManager = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.equipoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButtonUbicacion);
            this.groupBox1.Controls.Add(this.radioButtonEstado);
            this.groupBox1.Controls.Add(this.radioButtonNombreCPU);
            this.groupBox1.Controls.Add(this.radioButtonIPCPU);
            this.groupBox1.Controls.Add(this.radioButtonActivoFijo);
            this.groupBox1.Controls.Add(this.radioButtonTipoEquipo);
            this.groupBox1.Controls.Add(this.radioButtonSerie);
            this.groupBox1.Controls.Add(this.radioButtonFechaIngreso);
            this.groupBox1.Controls.Add(this.radioButtonModelo);
            this.groupBox1.Controls.Add(this.radioButtonUsuario);
            this.groupBox1.Controls.Add(this.radioButtonMarca);
            this.groupBox1.Controls.Add(this.radioButtonID);
            this.groupBox1.Controls.Add(this.txtBuscar);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(196, 138);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(796, 302);
            this.groupBox1.TabIndex = 76;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Buscar por:";
            // 
            // radioButtonUbicacion
            // 
            this.radioButtonUbicacion.Location = new System.Drawing.Point(548, 127);
            this.radioButtonUbicacion.Name = "radioButtonUbicacion";
            this.radioButtonUbicacion.Size = new System.Drawing.Size(151, 34);
            this.radioButtonUbicacion.TabIndex = 81;
            this.radioButtonUbicacion.TabStop = true;
            this.radioButtonUbicacion.Text = "Ubicación anterior";
            this.radioButtonUbicacion.UseVisualStyleBackColor = true;
            // 
            // radioButtonEstado
            // 
            this.radioButtonEstado.Location = new System.Drawing.Point(548, 87);
            this.radioButtonEstado.Name = "radioButtonEstado";
            this.radioButtonEstado.Size = new System.Drawing.Size(151, 34);
            this.radioButtonEstado.TabIndex = 80;
            this.radioButtonEstado.TabStop = true;
            this.radioButtonEstado.Text = "Estado";
            this.radioButtonEstado.UseVisualStyleBackColor = true;
            // 
            // radioButtonNombreCPU
            // 
            this.radioButtonNombreCPU.Location = new System.Drawing.Point(548, 47);
            this.radioButtonNombreCPU.Name = "radioButtonNombreCPU";
            this.radioButtonNombreCPU.Size = new System.Drawing.Size(196, 34);
            this.radioButtonNombreCPU.TabIndex = 79;
            this.radioButtonNombreCPU.TabStop = true;
            this.radioButtonNombreCPU.Text = "Nombre CPU (CPU)";
            this.radioButtonNombreCPU.UseVisualStyleBackColor = true;
            // 
            // radioButtonIPCPU
            // 
            this.radioButtonIPCPU.Location = new System.Drawing.Point(411, 127);
            this.radioButtonIPCPU.Name = "radioButtonIPCPU";
            this.radioButtonIPCPU.Size = new System.Drawing.Size(151, 34);
            this.radioButtonIPCPU.TabIndex = 78;
            this.radioButtonIPCPU.TabStop = true;
            this.radioButtonIPCPU.Text = "IP (CPU)";
            this.radioButtonIPCPU.UseVisualStyleBackColor = true;
            // 
            // radioButtonActivoFijo
            // 
            this.radioButtonActivoFijo.Location = new System.Drawing.Point(411, 87);
            this.radioButtonActivoFijo.Name = "radioButtonActivoFijo";
            this.radioButtonActivoFijo.Size = new System.Drawing.Size(151, 34);
            this.radioButtonActivoFijo.TabIndex = 77;
            this.radioButtonActivoFijo.TabStop = true;
            this.radioButtonActivoFijo.Text = "Activo fijo";
            this.radioButtonActivoFijo.UseVisualStyleBackColor = true;
            // 
            // radioButtonTipoEquipo
            // 
            this.radioButtonTipoEquipo.Location = new System.Drawing.Point(248, 47);
            this.radioButtonTipoEquipo.Name = "radioButtonTipoEquipo";
            this.radioButtonTipoEquipo.Size = new System.Drawing.Size(157, 34);
            this.radioButtonTipoEquipo.TabIndex = 76;
            this.radioButtonTipoEquipo.TabStop = true;
            this.radioButtonTipoEquipo.Text = "Tipo de equipo";
            this.radioButtonTipoEquipo.UseVisualStyleBackColor = true;
            // 
            // radioButtonSerie
            // 
            this.radioButtonSerie.Location = new System.Drawing.Point(411, 47);
            this.radioButtonSerie.Name = "radioButtonSerie";
            this.radioButtonSerie.Size = new System.Drawing.Size(151, 34);
            this.radioButtonSerie.TabIndex = 75;
            this.radioButtonSerie.TabStop = true;
            this.radioButtonSerie.Text = "Serie";
            this.radioButtonSerie.UseVisualStyleBackColor = true;
            // 
            // radioButtonFechaIngreso
            // 
            this.radioButtonFechaIngreso.Location = new System.Drawing.Point(46, 127);
            this.radioButtonFechaIngreso.Name = "radioButtonFechaIngreso";
            this.radioButtonFechaIngreso.Size = new System.Drawing.Size(196, 34);
            this.radioButtonFechaIngreso.TabIndex = 74;
            this.radioButtonFechaIngreso.TabStop = true;
            this.radioButtonFechaIngreso.Text = "Fecha de ingreso";
            this.radioButtonFechaIngreso.UseVisualStyleBackColor = true;
            this.radioButtonFechaIngreso.CheckedChanged += new System.EventHandler(this.radioButtonFechaIngreso_CheckedChanged);
            // 
            // radioButtonModelo
            // 
            this.radioButtonModelo.Location = new System.Drawing.Point(248, 127);
            this.radioButtonModelo.Name = "radioButtonModelo";
            this.radioButtonModelo.Size = new System.Drawing.Size(157, 34);
            this.radioButtonModelo.TabIndex = 73;
            this.radioButtonModelo.TabStop = true;
            this.radioButtonModelo.Text = "Modelo";
            this.radioButtonModelo.UseVisualStyleBackColor = true;
            // 
            // radioButtonUsuario
            // 
            this.radioButtonUsuario.Location = new System.Drawing.Point(46, 87);
            this.radioButtonUsuario.Name = "radioButtonUsuario";
            this.radioButtonUsuario.Size = new System.Drawing.Size(196, 34);
            this.radioButtonUsuario.TabIndex = 72;
            this.radioButtonUsuario.TabStop = true;
            this.radioButtonUsuario.Text = "Usuario";
            this.radioButtonUsuario.UseVisualStyleBackColor = true;
            // 
            // radioButtonMarca
            // 
            this.radioButtonMarca.Location = new System.Drawing.Point(248, 87);
            this.radioButtonMarca.Name = "radioButtonMarca";
            this.radioButtonMarca.Size = new System.Drawing.Size(157, 34);
            this.radioButtonMarca.TabIndex = 71;
            this.radioButtonMarca.TabStop = true;
            this.radioButtonMarca.Text = "Marca";
            this.radioButtonMarca.UseVisualStyleBackColor = true;
            // 
            // radioButtonID
            // 
            this.radioButtonID.Location = new System.Drawing.Point(44, 47);
            this.radioButtonID.Name = "radioButtonID";
            this.radioButtonID.Size = new System.Drawing.Size(196, 34);
            this.radioButtonID.TabIndex = 70;
            this.radioButtonID.TabStop = true;
            this.radioButtonID.Text = "ID";
            this.radioButtonID.UseVisualStyleBackColor = true;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(136, 229);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(608, 47);
            this.txtBuscar.TabIndex = 69;
            this.txtBuscar.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyUp);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 231);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 18);
            this.label3.TabIndex = 68;
            this.label3.Text = "Buscar:";
            // 
            // consultaGeneralEquiposDataGridView
            // 
            this.consultaGeneralEquiposDataGridView.AllowUserToAddRows = false;
            this.consultaGeneralEquiposDataGridView.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            this.consultaGeneralEquiposDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.consultaGeneralEquiposDataGridView.AutoGenerateColumns = false;
            this.consultaGeneralEquiposDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.consultaGeneralEquiposDataGridView.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.consultaGeneralEquiposDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.consultaGeneralEquiposDataGridView.ColumnHeadersHeight = 60;
            this.consultaGeneralEquiposDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.consultaGeneralEquiposDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idequipoDataGridViewTextBoxColumn,
            this.nombreusuarioDataGridViewTextBoxColumn,
            this.fechaingresoDataGridViewTextBoxColumn,
            this.nombretipoequipoDataGridViewTextBoxColumn,
            this.nombremarcaDataGridViewTextBoxColumn,
            this.descripcionequipoDataGridViewTextBoxColumn,
            this.modeloDataGridViewTextBoxColumn,
            this.serieDataGridViewTextBoxColumn,
            this.activofijoDataGridViewTextBoxColumn,
            this.ipequipoDataGridViewTextBoxColumn,
            this.nombreequipoDataGridViewTextBoxColumn,
            this.nombreestadoDataGridViewTextBoxColumn,
            this.nombreubicacionDataGridViewTextBoxColumn,
            this.observacionesDataGridViewTextBoxColumn});
            this.consultaGeneralEquiposDataGridView.DataSource = this.consultaGeneralEquiposBindingSource;
            this.consultaGeneralEquiposDataGridView.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.consultaGeneralEquiposDataGridView.Location = new System.Drawing.Point(3, 448);
            this.consultaGeneralEquiposDataGridView.Name = "consultaGeneralEquiposDataGridView";
            this.consultaGeneralEquiposDataGridView.ReadOnly = true;
            this.consultaGeneralEquiposDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.consultaGeneralEquiposDataGridView.RowHeadersVisible = false;
            this.consultaGeneralEquiposDataGridView.RowHeadersWidth = 80;
            this.consultaGeneralEquiposDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.consultaGeneralEquiposDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.consultaGeneralEquiposDataGridView.RowTemplate.Height = 24;
            this.consultaGeneralEquiposDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.consultaGeneralEquiposDataGridView.Size = new System.Drawing.Size(1154, 522);
            this.consultaGeneralEquiposDataGridView.TabIndex = 74;
            this.consultaGeneralEquiposDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.consultaGeneralEquiposDataGridView_CellContentClick);
            // 
            // idequipoDataGridViewTextBoxColumn
            // 
            this.idequipoDataGridViewTextBoxColumn.DataPropertyName = "id_equipo";
            this.idequipoDataGridViewTextBoxColumn.HeaderText = "ID equipo";
            this.idequipoDataGridViewTextBoxColumn.Name = "idequipoDataGridViewTextBoxColumn";
            this.idequipoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nombreusuarioDataGridViewTextBoxColumn
            // 
            this.nombreusuarioDataGridViewTextBoxColumn.DataPropertyName = "nombre_usuario";
            this.nombreusuarioDataGridViewTextBoxColumn.HeaderText = "Usuario";
            this.nombreusuarioDataGridViewTextBoxColumn.Name = "nombreusuarioDataGridViewTextBoxColumn";
            this.nombreusuarioDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // fechaingresoDataGridViewTextBoxColumn
            // 
            this.fechaingresoDataGridViewTextBoxColumn.DataPropertyName = "fecha_ingreso";
            this.fechaingresoDataGridViewTextBoxColumn.HeaderText = "Fecha de ingreso";
            this.fechaingresoDataGridViewTextBoxColumn.Name = "fechaingresoDataGridViewTextBoxColumn";
            this.fechaingresoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nombretipoequipoDataGridViewTextBoxColumn
            // 
            this.nombretipoequipoDataGridViewTextBoxColumn.DataPropertyName = "nombre_tipo_equipo";
            this.nombretipoequipoDataGridViewTextBoxColumn.HeaderText = "Tipo de equipo";
            this.nombretipoequipoDataGridViewTextBoxColumn.Name = "nombretipoequipoDataGridViewTextBoxColumn";
            this.nombretipoequipoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nombremarcaDataGridViewTextBoxColumn
            // 
            this.nombremarcaDataGridViewTextBoxColumn.DataPropertyName = "nombre_marca";
            this.nombremarcaDataGridViewTextBoxColumn.HeaderText = "Marca";
            this.nombremarcaDataGridViewTextBoxColumn.Name = "nombremarcaDataGridViewTextBoxColumn";
            this.nombremarcaDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // descripcionequipoDataGridViewTextBoxColumn
            // 
            this.descripcionequipoDataGridViewTextBoxColumn.DataPropertyName = "descripcion_equipo";
            this.descripcionequipoDataGridViewTextBoxColumn.HeaderText = "Descripción";
            this.descripcionequipoDataGridViewTextBoxColumn.Name = "descripcionequipoDataGridViewTextBoxColumn";
            this.descripcionequipoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // modeloDataGridViewTextBoxColumn
            // 
            this.modeloDataGridViewTextBoxColumn.DataPropertyName = "modelo";
            this.modeloDataGridViewTextBoxColumn.HeaderText = "Modelo";
            this.modeloDataGridViewTextBoxColumn.Name = "modeloDataGridViewTextBoxColumn";
            this.modeloDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // serieDataGridViewTextBoxColumn
            // 
            this.serieDataGridViewTextBoxColumn.DataPropertyName = "serie";
            this.serieDataGridViewTextBoxColumn.HeaderText = "Serie";
            this.serieDataGridViewTextBoxColumn.Name = "serieDataGridViewTextBoxColumn";
            this.serieDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // activofijoDataGridViewTextBoxColumn
            // 
            this.activofijoDataGridViewTextBoxColumn.DataPropertyName = "activo_fijo";
            this.activofijoDataGridViewTextBoxColumn.HeaderText = "Activo fijo";
            this.activofijoDataGridViewTextBoxColumn.Name = "activofijoDataGridViewTextBoxColumn";
            this.activofijoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // ipequipoDataGridViewTextBoxColumn
            // 
            this.ipequipoDataGridViewTextBoxColumn.DataPropertyName = "ip_equipo";
            this.ipequipoDataGridViewTextBoxColumn.HeaderText = "IP";
            this.ipequipoDataGridViewTextBoxColumn.Name = "ipequipoDataGridViewTextBoxColumn";
            this.ipequipoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nombreequipoDataGridViewTextBoxColumn
            // 
            this.nombreequipoDataGridViewTextBoxColumn.DataPropertyName = "nombre_equipo";
            this.nombreequipoDataGridViewTextBoxColumn.HeaderText = "Nombre de equipo";
            this.nombreequipoDataGridViewTextBoxColumn.Name = "nombreequipoDataGridViewTextBoxColumn";
            this.nombreequipoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nombreestadoDataGridViewTextBoxColumn
            // 
            this.nombreestadoDataGridViewTextBoxColumn.DataPropertyName = "nombre_estado";
            this.nombreestadoDataGridViewTextBoxColumn.HeaderText = "Estado";
            this.nombreestadoDataGridViewTextBoxColumn.Name = "nombreestadoDataGridViewTextBoxColumn";
            this.nombreestadoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nombreubicacionDataGridViewTextBoxColumn
            // 
            this.nombreubicacionDataGridViewTextBoxColumn.DataPropertyName = "nombre_ubicacion";
            this.nombreubicacionDataGridViewTextBoxColumn.HeaderText = "Ubicación anterior";
            this.nombreubicacionDataGridViewTextBoxColumn.Name = "nombreubicacionDataGridViewTextBoxColumn";
            this.nombreubicacionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // observacionesDataGridViewTextBoxColumn
            // 
            this.observacionesDataGridViewTextBoxColumn.DataPropertyName = "observaciones";
            this.observacionesDataGridViewTextBoxColumn.HeaderText = "Observaciones";
            this.observacionesDataGridViewTextBoxColumn.Name = "observacionesDataGridViewTextBoxColumn";
            this.observacionesDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // consultaGeneralEquiposBindingSource
            // 
            this.consultaGeneralEquiposBindingSource.DataMember = "ConsultaGeneralEquipos";
            this.consultaGeneralEquiposBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // bdInventarioHospitalLaPazDataSet
            // 
            this.bdInventarioHospitalLaPazDataSet.DataSetName = "bdInventarioHospitalLaPazDataSet";
            this.bdInventarioHospitalLaPazDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // consultaGeneralEquiposBindingSource1
            // 
            this.consultaGeneralEquiposBindingSource1.DataMember = "ConsultaGeneralEquipos";
            this.consultaGeneralEquiposBindingSource1.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.lapaz;
            this.pictureBox2.Location = new System.Drawing.Point(42, 49);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(237, 62);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 73;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.inventory;
            this.pictureBox1.Location = new System.Drawing.Point(13, 11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(24, 26);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 72;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Lucida Sans", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(51, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 25);
            this.label1.TabIndex = 71;
            this.label1.Text = "CONSULTA DE EQUIPO";
            // 
            // consultaGeneralEquiposTableAdapter1
            // 
            this.consultaGeneralEquiposTableAdapter1.ClearBeforeFill = true;
            // 
            // equipoBindingSource
            // 
            this.equipoBindingSource.DataMember = "equipo";
            this.equipoBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // equipoTableAdapter
            // 
            this.equipoTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.equipoTableAdapter = this.equipoTableAdapter;
            this.tableAdapterManager.estadosTableAdapter = null;
            this.tableAdapterManager.marcasTableAdapter = null;
            this.tableAdapterManager.tipo_equipoTableAdapter = null;
            this.tableAdapterManager.ubicacionesTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.usuario_administradorTableAdapter = null;
            this.tableAdapterManager.usuariosTableAdapter = null;
            // 
            // consultaEquipo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1143, 988);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.consultaGeneralEquiposDataGridView);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "consultaEquipo";
            this.Text = "consultaEquipo";
            this.Load += new System.EventHandler(this.consultaEquipo_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.equipoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButtonUbicacion;
        private System.Windows.Forms.RadioButton radioButtonEstado;
        private System.Windows.Forms.RadioButton radioButtonNombreCPU;
        private System.Windows.Forms.RadioButton radioButtonIPCPU;
        private System.Windows.Forms.RadioButton radioButtonActivoFijo;
        private System.Windows.Forms.RadioButton radioButtonTipoEquipo;
        private System.Windows.Forms.RadioButton radioButtonSerie;
        private System.Windows.Forms.RadioButton radioButtonFechaIngreso;
        private System.Windows.Forms.RadioButton radioButtonModelo;
        private System.Windows.Forms.RadioButton radioButtonUsuario;
        private System.Windows.Forms.RadioButton radioButtonMarca;
        private System.Windows.Forms.RadioButton radioButtonID;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView consultaGeneralEquiposDataGridView;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private bdInventarioHospitalLaPazDataSet bdInventarioHospitalLaPazDataSet;
        private System.Windows.Forms.BindingSource consultaGeneralEquiposBindingSource1;
        private bdInventarioHospitalLaPazDataSetTableAdapters.ConsultaGeneralEquiposTableAdapter consultaGeneralEquiposTableAdapter1;
        private System.Windows.Forms.BindingSource equipoBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.equipoTableAdapter equipoTableAdapter;
        private bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridViewTextBoxColumn idequipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombreusuarioDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechaingresoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombretipoequipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombremarcaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcionequipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn modeloDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn serieDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn activofijoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ipequipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombreequipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombreestadoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombreubicacionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn observacionesDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource consultaGeneralEquiposBindingSource;
    }
}