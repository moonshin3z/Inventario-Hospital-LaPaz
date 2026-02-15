namespace Inventario_Hospital_La_Paz
{
    partial class consultaUbicaciones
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
            this.consultaGeneralEquiposDataGridView = new System.Windows.Forms.DataGridView();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.bdInventarioHospitalLaPazDataSet = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSet();
            this.ubicacionesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ubicacionesTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.ubicacionesTableAdapter();
            this.idubicacionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombreubicacionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcionubicacionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ubicacionesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // consultaGeneralEquiposDataGridView
            // 
            this.consultaGeneralEquiposDataGridView.AllowUserToAddRows = false;
            this.consultaGeneralEquiposDataGridView.AllowUserToDeleteRows = false;
            this.consultaGeneralEquiposDataGridView.AllowUserToResizeRows = false;
            this.consultaGeneralEquiposDataGridView.AutoGenerateColumns = false;
            this.consultaGeneralEquiposDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.consultaGeneralEquiposDataGridView.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.consultaGeneralEquiposDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.consultaGeneralEquiposDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.consultaGeneralEquiposDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.consultaGeneralEquiposDataGridView.ColumnHeadersHeight = 56;
            this.consultaGeneralEquiposDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idubicacionDataGridViewTextBoxColumn,
            this.nombreubicacionDataGridViewTextBoxColumn,
            this.descripcionubicacionDataGridViewTextBoxColumn});
            this.consultaGeneralEquiposDataGridView.DataSource = this.ubicacionesBindingSource;
            this.consultaGeneralEquiposDataGridView.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.consultaGeneralEquiposDataGridView.Location = new System.Drawing.Point(322, 249);
            this.consultaGeneralEquiposDataGridView.Name = "consultaGeneralEquiposDataGridView";
            this.consultaGeneralEquiposDataGridView.ReadOnly = true;
            this.consultaGeneralEquiposDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.consultaGeneralEquiposDataGridView.RowHeadersWidth = 100;
            this.consultaGeneralEquiposDataGridView.RowTemplate.Height = 24;
            this.consultaGeneralEquiposDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.consultaGeneralEquiposDataGridView.Size = new System.Drawing.Size(364, 490);
            this.consultaGeneralEquiposDataGridView.TabIndex = 93;
            this.consultaGeneralEquiposDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.consultaGeneralEquiposDataGridView_CellContentClick);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(322, 177);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(364, 47);
            this.txtBuscar.TabIndex = 92;
            this.txtBuscar.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyUp);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(227, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 18);
            this.label3.TabIndex = 91;
            this.label3.Text = "Buscar:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Lucida Sans", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(311, 25);
            this.label1.TabIndex = 88;
            this.label1.Text = "CONSULTA DE UBICACIONES";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.lapaz;
            this.pictureBox2.Location = new System.Drawing.Point(18, 61);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(237, 62);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 90;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.place;
            this.pictureBox1.Location = new System.Drawing.Point(18, 12);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(24, 26);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 89;
            this.pictureBox1.TabStop = false;
            // 
            // bdInventarioHospitalLaPazDataSet
            // 
            this.bdInventarioHospitalLaPazDataSet.DataSetName = "bdInventarioHospitalLaPazDataSet";
            this.bdInventarioHospitalLaPazDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ubicacionesBindingSource
            // 
            this.ubicacionesBindingSource.DataMember = "ubicaciones";
            this.ubicacionesBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // ubicacionesTableAdapter
            // 
            this.ubicacionesTableAdapter.ClearBeforeFill = true;
            // 
            // idubicacionDataGridViewTextBoxColumn
            // 
            this.idubicacionDataGridViewTextBoxColumn.DataPropertyName = "id_ubicacion";
            this.idubicacionDataGridViewTextBoxColumn.HeaderText = "ID ubicación";
            this.idubicacionDataGridViewTextBoxColumn.Name = "idubicacionDataGridViewTextBoxColumn";
            this.idubicacionDataGridViewTextBoxColumn.ReadOnly = true;
            this.idubicacionDataGridViewTextBoxColumn.Width = 85;
            // 
            // nombreubicacionDataGridViewTextBoxColumn
            // 
            this.nombreubicacionDataGridViewTextBoxColumn.DataPropertyName = "nombre_ubicacion";
            this.nombreubicacionDataGridViewTextBoxColumn.HeaderText = "Nombre de ubicación";
            this.nombreubicacionDataGridViewTextBoxColumn.Name = "nombreubicacionDataGridViewTextBoxColumn";
            this.nombreubicacionDataGridViewTextBoxColumn.ReadOnly = true;
            this.nombreubicacionDataGridViewTextBoxColumn.Width = 80;
            // 
            // descripcionubicacionDataGridViewTextBoxColumn
            // 
            this.descripcionubicacionDataGridViewTextBoxColumn.DataPropertyName = "descripcion_ubicacion";
            this.descripcionubicacionDataGridViewTextBoxColumn.HeaderText = "Descripción";
            this.descripcionubicacionDataGridViewTextBoxColumn.Name = "descripcionubicacionDataGridViewTextBoxColumn";
            this.descripcionubicacionDataGridViewTextBoxColumn.ReadOnly = true;
            this.descripcionubicacionDataGridViewTextBoxColumn.Width = 88;
            // 
            // consultaUbicaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(945, 790);
            this.Controls.Add(this.consultaGeneralEquiposDataGridView);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "consultaUbicaciones";
            this.Text = "consultaUbicaciones";
            this.Load += new System.EventHandler(this.consultaUbicaciones_Load);
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ubicacionesBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView consultaGeneralEquiposDataGridView;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private bdInventarioHospitalLaPazDataSet bdInventarioHospitalLaPazDataSet;
        private System.Windows.Forms.BindingSource ubicacionesBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.ubicacionesTableAdapter ubicacionesTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idubicacionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombreubicacionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcionubicacionDataGridViewTextBoxColumn;
    }
}