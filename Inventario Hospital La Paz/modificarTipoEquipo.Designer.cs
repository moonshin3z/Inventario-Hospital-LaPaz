namespace Inventario_Hospital_La_Paz
{
    partial class modificarTipoEquipo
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
            this.label2 = new System.Windows.Forms.Label();
            this.consultaGeneralEquiposDataGridView = new System.Windows.Forms.DataGridView();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.bdInventarioHospitalLaPazDataSet = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSet();
            this.tipoequipoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tipo_equipoTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.tipo_equipoTableAdapter();
            this.idtipoequipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombretipoequipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripciontipoequipoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoequipoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 252);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(331, 18);
            this.label2.TabIndex = 80;
            this.label2.Text = "SELECCIONE EL EQUIPO A MODIFICAR:";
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
            this.idtipoequipoDataGridViewTextBoxColumn,
            this.nombretipoequipoDataGridViewTextBoxColumn,
            this.descripciontipoequipoDataGridViewTextBoxColumn});
            this.consultaGeneralEquiposDataGridView.DataSource = this.tipoequipoBindingSource;
            this.consultaGeneralEquiposDataGridView.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.consultaGeneralEquiposDataGridView.Location = new System.Drawing.Point(347, 242);
            this.consultaGeneralEquiposDataGridView.Name = "consultaGeneralEquiposDataGridView";
            this.consultaGeneralEquiposDataGridView.ReadOnly = true;
            this.consultaGeneralEquiposDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.consultaGeneralEquiposDataGridView.RowHeadersWidth = 100;
            this.consultaGeneralEquiposDataGridView.RowTemplate.Height = 24;
            this.consultaGeneralEquiposDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.consultaGeneralEquiposDataGridView.Size = new System.Drawing.Size(340, 490);
            this.consultaGeneralEquiposDataGridView.TabIndex = 79;
            this.consultaGeneralEquiposDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.consultaGeneralEquiposDataGridView_CellContentClick);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(337, 172);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(366, 47);
            this.txtBuscar.TabIndex = 78;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            this.txtBuscar.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyUp);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(242, 181);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 18);
            this.label3.TabIndex = 77;
            this.label3.Text = "Buscar:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Lucida Sans", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 13);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(384, 25);
            this.label1.TabIndex = 74;
            this.label1.Text = "MODIFICACIÓN DE TIPO DE EQUIPO";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.lapaz;
            this.pictureBox2.Location = new System.Drawing.Point(18, 61);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(237, 62);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 76;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.inventory__1_;
            this.pictureBox1.Location = new System.Drawing.Point(18, 12);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(24, 26);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 75;
            this.pictureBox1.TabStop = false;
            // 
            // bdInventarioHospitalLaPazDataSet
            // 
            this.bdInventarioHospitalLaPazDataSet.DataSetName = "bdInventarioHospitalLaPazDataSet";
            this.bdInventarioHospitalLaPazDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tipoequipoBindingSource
            // 
            this.tipoequipoBindingSource.DataMember = "tipo_equipo";
            this.tipoequipoBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // tipo_equipoTableAdapter
            // 
            this.tipo_equipoTableAdapter.ClearBeforeFill = true;
            // 
            // idtipoequipoDataGridViewTextBoxColumn
            // 
            this.idtipoequipoDataGridViewTextBoxColumn.DataPropertyName = "id_tipo_equipo";
            this.idtipoequipoDataGridViewTextBoxColumn.HeaderText = "ID tipo de equipo";
            this.idtipoequipoDataGridViewTextBoxColumn.Name = "idtipoequipoDataGridViewTextBoxColumn";
            this.idtipoequipoDataGridViewTextBoxColumn.ReadOnly = true;
            this.idtipoequipoDataGridViewTextBoxColumn.Width = 75;
            // 
            // nombretipoequipoDataGridViewTextBoxColumn
            // 
            this.nombretipoequipoDataGridViewTextBoxColumn.DataPropertyName = "nombre_tipo_equipo";
            this.nombretipoequipoDataGridViewTextBoxColumn.HeaderText = "Nombre de tipo de equipo";
            this.nombretipoequipoDataGridViewTextBoxColumn.Name = "nombretipoequipoDataGridViewTextBoxColumn";
            this.nombretipoequipoDataGridViewTextBoxColumn.ReadOnly = true;
            this.nombretipoequipoDataGridViewTextBoxColumn.Width = 80;
            // 
            // descripciontipoequipoDataGridViewTextBoxColumn
            // 
            this.descripciontipoequipoDataGridViewTextBoxColumn.DataPropertyName = "descripcion_tipo_equipo";
            this.descripciontipoequipoDataGridViewTextBoxColumn.HeaderText = "Descripción";
            this.descripciontipoequipoDataGridViewTextBoxColumn.Name = "descripciontipoequipoDataGridViewTextBoxColumn";
            this.descripciontipoequipoDataGridViewTextBoxColumn.ReadOnly = true;
            this.descripciontipoequipoDataGridViewTextBoxColumn.Width = 88;
            // 
            // modificarTipoEquipo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1093, 752);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.consultaGeneralEquiposDataGridView);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "modificarTipoEquipo";
            this.Text = "modificarTipoEquipo";
            this.Load += new System.EventHandler(this.modificarTipoEquipo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoequipoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView consultaGeneralEquiposDataGridView;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private bdInventarioHospitalLaPazDataSet bdInventarioHospitalLaPazDataSet;
        private System.Windows.Forms.BindingSource tipoequipoBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.tipo_equipoTableAdapter tipo_equipoTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idtipoequipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombretipoequipoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripciontipoequipoDataGridViewTextBoxColumn;
    }
}