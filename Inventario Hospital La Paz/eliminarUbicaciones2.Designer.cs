namespace Inventario_Hospital_La_Paz
{
    partial class eliminarUbicaciones2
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
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDescripcionUbicacion = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombreUbicacion = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.bdInventarioHospitalLaPazDataSet = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSet();
            this.ubicacionesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ubicacionesTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.ubicacionesTableAdapter();
            this.tableAdapterManager = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ubicacionesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(37, 273);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(466, 48);
            this.button1.TabIndex = 128;
            this.button1.Text = "Eliminar ubicación";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(24, 189);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 18);
            this.label3.TabIndex = 126;
            this.label3.Text = "Descripción:";
            // 
            // txtDescripcionUbicacion
            // 
            this.txtDescripcionUbicacion.Enabled = false;
            this.txtDescripcionUbicacion.Location = new System.Drawing.Point(212, 172);
            this.txtDescripcionUbicacion.Margin = new System.Windows.Forms.Padding(2);
            this.txtDescripcionUbicacion.Multiline = true;
            this.txtDescripcionUbicacion.Name = "txtDescripcionUbicacion";
            this.txtDescripcionUbicacion.Size = new System.Drawing.Size(291, 79);
            this.txtDescripcionUbicacion.TabIndex = 125;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(23, 151);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 18);
            this.label2.TabIndex = 124;
            this.label2.Text = "Nombre de la ubicación:";
            // 
            // txtNombreUbicacion
            // 
            this.txtNombreUbicacion.Enabled = false;
            this.txtNombreUbicacion.Location = new System.Drawing.Point(212, 139);
            this.txtNombreUbicacion.Margin = new System.Windows.Forms.Padding(2);
            this.txtNombreUbicacion.Multiline = true;
            this.txtNombreUbicacion.Name = "txtNombreUbicacion";
            this.txtNombreUbicacion.Size = new System.Drawing.Size(291, 35);
            this.txtNombreUbicacion.TabIndex = 123;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Inventario_Hospital_La_Paz.Properties.Resources.lapaz;
            this.pictureBox2.Location = new System.Drawing.Point(409, 12);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(178, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 122;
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
            this.pictureBox1.TabIndex = 121;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Lucida Sans", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(335, 25);
            this.label1.TabIndex = 120;
            this.label1.Text = "ELIMINACIÓN DE UBICACIONES";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(11, 89);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(208, 20);
            this.label6.TabIndex = 129;
            this.label6.Text = "Datos que se eliminarán:";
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
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.equipoTableAdapter = null;
            this.tableAdapterManager.estadosTableAdapter = null;
            this.tableAdapterManager.marcasTableAdapter = null;
            this.tableAdapterManager.tipo_equipoTableAdapter = null;
            this.tableAdapterManager.ubicacionesTableAdapter = this.ubicacionesTableAdapter;
            this.tableAdapterManager.UpdateOrder = Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.usuario_administradorTableAdapter = null;
            this.tableAdapterManager.usuariosTableAdapter = null;
            // 
            // eliminarUbicaciones2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(751, 467);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDescripcionUbicacion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNombreUbicacion);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "eliminarUbicaciones2";
            this.Text = "eliminarUbicaciones2";
            this.Load += new System.EventHandler(this.eliminarUbicaciones2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ubicacionesBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDescripcionUbicacion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNombreUbicacion;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private bdInventarioHospitalLaPazDataSet bdInventarioHospitalLaPazDataSet;
        private System.Windows.Forms.BindingSource ubicacionesBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.ubicacionesTableAdapter ubicacionesTableAdapter;
        private bdInventarioHospitalLaPazDataSetTableAdapters.TableAdapterManager tableAdapterManager;
    }
}