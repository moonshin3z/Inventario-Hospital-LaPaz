namespace Inventario_Hospital_La_Paz
{
    partial class modificarMarca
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.consultaGeneralEquiposDataGridView = new System.Windows.Forms.DataGridView();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bdInventarioHospitalLaPazDataSet = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSet();
            this.marcasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.marcasTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.marcasTableAdapter();
            this.idmarcaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombremarcaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcionmarcaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.marcasBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Lucida Sans", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(44, 13);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(304, 25);
            this.label1.TabIndex = 66;
            this.label1.Text = "MODIFICACIÓN DE MARCAS";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(343, 172);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(366, 47);
            this.txtBuscar.TabIndex = 71;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            this.txtBuscar.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyUp);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(248, 181);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 18);
            this.label3.TabIndex = 70;
            this.label3.Text = "Buscar:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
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
            this.idmarcaDataGridViewTextBoxColumn,
            this.nombremarcaDataGridViewTextBoxColumn,
            this.descripcionmarcaDataGridViewTextBoxColumn});
            this.consultaGeneralEquiposDataGridView.DataSource = this.marcasBindingSource;
            this.consultaGeneralEquiposDataGridView.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.consultaGeneralEquiposDataGridView.Location = new System.Drawing.Point(353, 242);
            this.consultaGeneralEquiposDataGridView.Name = "consultaGeneralEquiposDataGridView";
            this.consultaGeneralEquiposDataGridView.ReadOnly = true;
            this.consultaGeneralEquiposDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.consultaGeneralEquiposDataGridView.RowHeadersWidth = 100;
            this.consultaGeneralEquiposDataGridView.RowTemplate.Height = 24;
            this.consultaGeneralEquiposDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.consultaGeneralEquiposDataGridView.Size = new System.Drawing.Size(340, 490);
            this.consultaGeneralEquiposDataGridView.TabIndex = 72;
            this.consultaGeneralEquiposDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.consultaGeneralEquiposDataGridView_CellContentClick);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.lapaz;
            this.pictureBox2.Location = new System.Drawing.Point(18, 61);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(237, 62);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 68;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.price;
            this.pictureBox1.Location = new System.Drawing.Point(18, 12);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(24, 26);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 67;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(57, 253);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(274, 18);
            this.label2.TabIndex = 73;
            this.label2.Text = "Seleccione la marca a modificar:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // bdInventarioHospitalLaPazDataSet
            // 
            this.bdInventarioHospitalLaPazDataSet.DataSetName = "bdInventarioHospitalLaPazDataSet";
            this.bdInventarioHospitalLaPazDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // marcasBindingSource
            // 
            this.marcasBindingSource.DataMember = "marcas";
            this.marcasBindingSource.DataSource = this.bdInventarioHospitalLaPazDataSet;
            // 
            // marcasTableAdapter
            // 
            this.marcasTableAdapter.ClearBeforeFill = true;
            // 
            // idmarcaDataGridViewTextBoxColumn
            // 
            this.idmarcaDataGridViewTextBoxColumn.DataPropertyName = "id_marca";
            this.idmarcaDataGridViewTextBoxColumn.HeaderText = "ID marca";
            this.idmarcaDataGridViewTextBoxColumn.Name = "idmarcaDataGridViewTextBoxColumn";
            this.idmarcaDataGridViewTextBoxColumn.ReadOnly = true;
            this.idmarcaDataGridViewTextBoxColumn.Width = 70;
            // 
            // nombremarcaDataGridViewTextBoxColumn
            // 
            this.nombremarcaDataGridViewTextBoxColumn.DataPropertyName = "nombre_marca";
            this.nombremarcaDataGridViewTextBoxColumn.HeaderText = "Nombre de la marca";
            this.nombremarcaDataGridViewTextBoxColumn.Name = "nombremarcaDataGridViewTextBoxColumn";
            this.nombremarcaDataGridViewTextBoxColumn.ReadOnly = true;
            this.nombremarcaDataGridViewTextBoxColumn.Width = 80;
            // 
            // descripcionmarcaDataGridViewTextBoxColumn
            // 
            this.descripcionmarcaDataGridViewTextBoxColumn.DataPropertyName = "descripcion_marca";
            this.descripcionmarcaDataGridViewTextBoxColumn.HeaderText = "Descripción";
            this.descripcionmarcaDataGridViewTextBoxColumn.Name = "descripcionmarcaDataGridViewTextBoxColumn";
            this.descripcionmarcaDataGridViewTextBoxColumn.ReadOnly = true;
            this.descripcionmarcaDataGridViewTextBoxColumn.Width = 88;
            // 
            // modificarMarca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1133, 789);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.consultaGeneralEquiposDataGridView);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "modificarMarca";
            this.Text = "modificarMarca";
            this.Load += new System.EventHandler(this.modificarMarca_Load);
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.marcasBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView consultaGeneralEquiposDataGridView;
        private System.Windows.Forms.Label label2;
        private bdInventarioHospitalLaPazDataSet bdInventarioHospitalLaPazDataSet;
        private System.Windows.Forms.BindingSource marcasBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.marcasTableAdapter marcasTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idmarcaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombremarcaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcionmarcaDataGridViewTextBoxColumn;
    }
}