namespace Inventario_Hospital_La_Paz
{
    partial class modificarEquipo2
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
            this.ubicacionesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bdInventarioHospitalLaPazDataSet = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSet();
            this.estadosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.marcasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tipoequipoBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.usuariosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.equipoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tableAdapterManager = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager();
            this.equipoTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.equipoTableAdapter();
            this.estadosTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.estadosTableAdapter();
            this.marcasTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.marcasTableAdapter();
            this.tipo_equipoTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.tipo_equipoTableAdapter();
            this.ubicacionesTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.ubicacionesTableAdapter();
            this.usuariosTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.usuariosTableAdapter();
            this.tipoequipoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtIPCPU = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.cbxUbicacionAnterior = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cbxEstado = new System.Windows.Forms.ComboBox();
            this.lblNombreCPU = new System.Windows.Forms.Label();
            this.txtNombreCPU = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtActivoFijo = new System.Windows.Forms.TextBox();
            this.lblIPCPU = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSerie = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtmodelo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxMarcaEquipo = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxTipoEquipo = new System.Windows.Forms.ComboBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxUsuario = new System.Windows.Forms.ComboBox();
            this.txtfechaIngreso = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.ubicacionesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.estadosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.marcasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoequipoBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.equipoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoequipoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // ubicacionesBindingSource
            // 
            this.ubicacionesBindingSource.DataMember = "ubicaciones";
            this.ubicacionesBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // bdInventarioHospitalLaPazDataSet
            // 
            this.bdInventarioHospitalLaPazDataSet.DataSetName = "bdInventarioHospitalLaPazDataSet";
            this.bdInventarioHospitalLaPazDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // estadosBindingSource
            // 
            this.estadosBindingSource.DataMember = "estados";
            this.estadosBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // marcasBindingSource
            // 
            this.marcasBindingSource.DataMember = "marcas";
            this.marcasBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // tipoequipoBindingSource1
            // 
            this.tipoequipoBindingSource1.DataMember = "tipo_equipo";
            this.tipoequipoBindingSource1.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // usuariosBindingSource
            // 
            this.usuariosBindingSource.DataMember = "usuarios";
            this.usuariosBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // equipoBindingSource
            // 
            this.equipoBindingSource.DataMember = "equipo";
            this.equipoBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.equipoTableAdapter = this.equipoTableAdapter;
            this.tableAdapterManager.estadosTableAdapter = this.estadosTableAdapter;
            this.tableAdapterManager.marcasTableAdapter = this.marcasTableAdapter;
            this.tableAdapterManager.tipo_equipoTableAdapter = this.tipo_equipoTableAdapter;
            this.tableAdapterManager.ubicacionesTableAdapter = this.ubicacionesTableAdapter;
            this.tableAdapterManager.UpdateOrder = Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.usuario_administradorTableAdapter = null;
            this.tableAdapterManager.usuariosTableAdapter = this.usuariosTableAdapter;
            // 
            // equipoTableAdapter
            // 
            this.equipoTableAdapter.ClearBeforeFill = true;
            // 
            // estadosTableAdapter
            // 
            this.estadosTableAdapter.ClearBeforeFill = true;
            // 
            // marcasTableAdapter
            // 
            this.marcasTableAdapter.ClearBeforeFill = true;
            // 
            // tipo_equipoTableAdapter
            // 
            this.tipo_equipoTableAdapter.ClearBeforeFill = true;
            // 
            // ubicacionesTableAdapter
            // 
            this.ubicacionesTableAdapter.ClearBeforeFill = true;
            // 
            // usuariosTableAdapter
            // 
            this.usuariosTableAdapter.ClearBeforeFill = true;
            // 
            // tipoequipoBindingSource
            // 
            this.tipoequipoBindingSource.DataMember = "tipo_equipo";
            this.tipoequipoBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // txtIPCPU
            // 
            this.txtIPCPU.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIPCPU.Location = new System.Drawing.Point(914, 151);
            this.txtIPCPU.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtIPCPU.Multiline = true;
            this.txtIPCPU.Name = "txtIPCPU";
            this.txtIPCPU.Size = new System.Drawing.Size(205, 22);
            this.txtIPCPU.TabIndex = 124;
            this.txtIPCPU.Visible = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Teal;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(729, 648);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(419, 59);
            this.button1.TabIndex = 123;
            this.button1.Text = "Registrar equipo";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(646, 669);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(77, 18);
            this.label15.TabIndex = 122;
            this.label15.Text = "(Opcional)";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(35, 622);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(142, 24);
            this.label16.TabIndex = 121;
            this.label16.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObservaciones.Location = new System.Drawing.Point(251, 628);
            this.txtObservaciones.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(388, 67);
            this.txtObservaciones.TabIndex = 120;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(38, 575);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(167, 24);
            this.label14.TabIndex = 119;
            this.label14.Text = "Ubicación anterior:";
            // 
            // cbxUbicacionAnterior
            // 
            this.cbxUbicacionAnterior.CausesValidation = false;
            this.cbxUbicacionAnterior.DataSource = this.ubicacionesBindingSource;
            this.cbxUbicacionAnterior.DisplayMember = "nombre_ubicacion";
            this.cbxUbicacionAnterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxUbicacionAnterior.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxUbicacionAnterior.FormattingEnabled = true;
            this.cbxUbicacionAnterior.ItemHeight = 16;
            this.cbxUbicacionAnterior.Location = new System.Drawing.Point(262, 582);
            this.cbxUbicacionAnterior.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxUbicacionAnterior.Name = "cbxUbicacionAnterior";
            this.cbxUbicacionAnterior.Size = new System.Drawing.Size(387, 24);
            this.cbxUbicacionAnterior.TabIndex = 118;
            this.cbxUbicacionAnterior.ValueMember = "id_ubicacion";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(38, 524);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(73, 24);
            this.label13.TabIndex = 117;
            this.label13.Text = "Estado:";
            // 
            // cbxEstado
            // 
            this.cbxEstado.CausesValidation = false;
            this.cbxEstado.DataSource = this.estadosBindingSource;
            this.cbxEstado.DisplayMember = "nombre_estado";
            this.cbxEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxEstado.FormattingEnabled = true;
            this.cbxEstado.ItemHeight = 16;
            this.cbxEstado.Location = new System.Drawing.Point(253, 530);
            this.cbxEstado.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxEstado.Name = "cbxEstado";
            this.cbxEstado.Size = new System.Drawing.Size(387, 24);
            this.cbxEstado.TabIndex = 116;
            this.cbxEstado.ValueMember = "id_estado";
            // 
            // lblNombreCPU
            // 
            this.lblNombreCPU.AutoSize = true;
            this.lblNombreCPU.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCPU.Location = new System.Drawing.Point(771, 208);
            this.lblNombreCPU.Name = "lblNombreCPU";
            this.lblNombreCPU.Size = new System.Drawing.Size(137, 18);
            this.lblNombreCPU.TabIndex = 115;
            this.lblNombreCPU.Text = "Nombre del equipo:";
            this.lblNombreCPU.Visible = false;
            // 
            // txtNombreCPU
            // 
            this.txtNombreCPU.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombreCPU.Location = new System.Drawing.Point(914, 206);
            this.txtNombreCPU.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNombreCPU.Multiline = true;
            this.txtNombreCPU.Name = "txtNombreCPU";
            this.txtNombreCPU.Size = new System.Drawing.Size(205, 22);
            this.txtNombreCPU.TabIndex = 114;
            this.txtNombreCPU.Visible = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(38, 467);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(94, 24);
            this.label11.TabIndex = 113;
            this.label11.Text = "Activo fijo:";
            // 
            // txtActivoFijo
            // 
            this.txtActivoFijo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtActivoFijo.Location = new System.Drawing.Point(254, 473);
            this.txtActivoFijo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtActivoFijo.Multiline = true;
            this.txtActivoFijo.Name = "txtActivoFijo";
            this.txtActivoFijo.Size = new System.Drawing.Size(387, 35);
            this.txtActivoFijo.TabIndex = 112;
            // 
            // lblIPCPU
            // 
            this.lblIPCPU.AutoSize = true;
            this.lblIPCPU.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIPCPU.Location = new System.Drawing.Point(771, 155);
            this.lblIPCPU.Name = "lblIPCPU";
            this.lblIPCPU.Size = new System.Drawing.Size(25, 18);
            this.lblIPCPU.TabIndex = 111;
            this.lblIPCPU.Text = "IP:";
            this.lblIPCPU.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(35, 417);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 24);
            this.label9.TabIndex = 110;
            this.label9.Text = "Serie:";
            // 
            // txtSerie
            // 
            this.txtSerie.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSerie.Location = new System.Drawing.Point(253, 423);
            this.txtSerie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSerie.Multiline = true;
            this.txtSerie.Name = "txtSerie";
            this.txtSerie.Size = new System.Drawing.Size(387, 35);
            this.txtSerie.TabIndex = 109;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(38, 360);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 24);
            this.label8.TabIndex = 108;
            this.label8.Text = "Modelo:";
            // 
            // txtmodelo
            // 
            this.txtmodelo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmodelo.Location = new System.Drawing.Point(254, 366);
            this.txtmodelo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtmodelo.Multiline = true;
            this.txtmodelo.Name = "txtmodelo";
            this.txtmodelo.Size = new System.Drawing.Size(387, 35);
            this.txtmodelo.TabIndex = 107;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(657, 308);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 18);
            this.label7.TabIndex = 106;
            this.label7.Text = "(Opcional)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(38, 262);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 24);
            this.label6.TabIndex = 105;
            this.label6.Text = "Descripción:";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(262, 263);
            this.txtDescripcion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(388, 67);
            this.txtDescripcion.TabIndex = 104;
            this.txtDescripcion.TextChanged += new System.EventHandler(this.txtDescripcion_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(35, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 24);
            this.label5.TabIndex = 103;
            this.label5.Text = "Marca:";
            // 
            // cbxMarcaEquipo
            // 
            this.cbxMarcaEquipo.CausesValidation = false;
            this.cbxMarcaEquipo.DataSource = this.marcasBindingSource;
            this.cbxMarcaEquipo.DisplayMember = "nombre_marca";
            this.cbxMarcaEquipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxMarcaEquipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxMarcaEquipo.FormattingEnabled = true;
            this.cbxMarcaEquipo.ItemHeight = 16;
            this.cbxMarcaEquipo.Location = new System.Drawing.Point(278, 223);
            this.cbxMarcaEquipo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxMarcaEquipo.Name = "cbxMarcaEquipo";
            this.cbxMarcaEquipo.Size = new System.Drawing.Size(387, 24);
            this.cbxMarcaEquipo.TabIndex = 102;
            this.cbxMarcaEquipo.ValueMember = "id_marca";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(144, 24);
            this.label4.TabIndex = 101;
            this.label4.Text = "Tipo de equipo:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 24);
            this.label3.TabIndex = 100;
            this.label3.Text = "Fecha:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(38, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(183, 24);
            this.label2.TabIndex = 98;
            this.label2.Text = "Usuario que registra:";
            // 
            // cbxTipoEquipo
            // 
            this.cbxTipoEquipo.CausesValidation = false;
            this.cbxTipoEquipo.DataSource = this.tipoequipoBindingSource;
            this.cbxTipoEquipo.DisplayMember = "nombre_tipo_equipo";
            this.cbxTipoEquipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxTipoEquipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxTipoEquipo.FormattingEnabled = true;
            this.cbxTipoEquipo.ItemHeight = 16;
            this.cbxTipoEquipo.Location = new System.Drawing.Point(278, 175);
            this.cbxTipoEquipo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxTipoEquipo.Name = "cbxTipoEquipo";
            this.cbxTipoEquipo.Size = new System.Drawing.Size(387, 24);
            this.cbxTipoEquipo.TabIndex = 97;
            this.cbxTipoEquipo.ValueMember = "id_tipo_equipo";
            this.cbxTipoEquipo.SelectedIndexChanged += new System.EventHandler(this.cbxTipoEquipo_SelectedIndexChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.lapaz;
            this.pictureBox2.Location = new System.Drawing.Point(882, 7);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(237, 62);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 95;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.inventory;
            this.pictureBox3.Location = new System.Drawing.Point(6, 8);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(32, 32);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 94;
            this.pictureBox3.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.White;
            this.label10.Font = new System.Drawing.Font("Lucida Sans", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(61, 12);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(293, 25);
            this.label10.TabIndex = 93;
            this.label10.Text = "MODIFICACIÓN DE EQUIPO";
            // 
            // cbxUsuario
            // 
            this.cbxUsuario.CausesValidation = false;
            this.cbxUsuario.DataSource = this.usuariosBindingSource;
            this.cbxUsuario.DisplayMember = "nombre_usuario";
            this.cbxUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxUsuario.FormattingEnabled = true;
            this.cbxUsuario.ItemHeight = 16;
            this.cbxUsuario.Location = new System.Drawing.Point(263, 77);
            this.cbxUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxUsuario.Name = "cbxUsuario";
            this.cbxUsuario.Size = new System.Drawing.Size(387, 24);
            this.cbxUsuario.TabIndex = 125;
            this.cbxUsuario.ValueMember = "id_usuario";
            // 
            // txtfechaIngreso
            // 
            this.txtfechaIngreso.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtfechaIngreso.CustomFormat = "dd/MMMM/yyyy";
            this.txtfechaIngreso.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtfechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtfechaIngreso.Location = new System.Drawing.Point(263, 118);
            this.txtfechaIngreso.Name = "txtfechaIngreso";
            this.txtfechaIngreso.Size = new System.Drawing.Size(388, 22);
            this.txtfechaIngreso.TabIndex = 127;
            // 
            // modificarEquipo2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1164, 758);
            this.Controls.Add(this.txtfechaIngreso);
            this.Controls.Add(this.cbxUsuario);
            this.Controls.Add(this.txtIPCPU);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.cbxUbicacionAnterior);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.cbxEstado);
            this.Controls.Add(this.lblNombreCPU);
            this.Controls.Add(this.txtNombreCPU);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtActivoFijo);
            this.Controls.Add(this.lblIPCPU);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtSerie);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtmodelo);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbxMarcaEquipo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbxTipoEquipo);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.label10);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "modificarEquipo2";
            this.Text = "modificarEquipo2";
            this.Load += new System.EventHandler(this.modificarEquipo2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ubicacionesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.estadosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.marcasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoequipoBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuariosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.equipoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoequipoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private bdInventarioHospitalLaPazDataSet bdInventarioHospitalLaPazDataSet;
        private System.Windows.Forms.BindingSource equipoBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private bdInventarioHospitalLaPazDataSetTableAdapters.equipoTableAdapter equipoTableAdapter;
        private bdInventarioHospitalLaPazDataSetTableAdapters.tipo_equipoTableAdapter tipo_equipoTableAdapter;
        private System.Windows.Forms.BindingSource tipoequipoBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.usuariosTableAdapter usuariosTableAdapter;
        private System.Windows.Forms.BindingSource usuariosBindingSource;
        private System.Windows.Forms.BindingSource tipoequipoBindingSource1;
        private bdInventarioHospitalLaPazDataSetTableAdapters.marcasTableAdapter marcasTableAdapter;
        private System.Windows.Forms.BindingSource marcasBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.estadosTableAdapter estadosTableAdapter;
        private System.Windows.Forms.BindingSource estadosBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.ubicacionesTableAdapter ubicacionesTableAdapter;
        private System.Windows.Forms.BindingSource ubicacionesBindingSource;
        private System.Windows.Forms.TextBox txtIPCPU;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cbxUbicacionAnterior;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cbxEstado;
        private System.Windows.Forms.Label lblNombreCPU;
        private System.Windows.Forms.TextBox txtNombreCPU;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtActivoFijo;
        private System.Windows.Forms.Label lblIPCPU;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtSerie;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtmodelo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbxMarcaEquipo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxTipoEquipo;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxUsuario;
        private System.Windows.Forms.DateTimePicker txtfechaIngreso;
    }
}