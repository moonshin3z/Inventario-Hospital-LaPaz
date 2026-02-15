namespace Inventario_Hospital_La_Paz
{
    partial class ReporteEquipo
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.consultaGeneralEquiposBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bdInventarioHospitalLaPazDataSet = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSet();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.consultaGeneralEquiposTableAdapter = new Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters.ConsultaGeneralEquiposTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).BeginInit();
            this.SuspendLayout();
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
            // reportViewer1
            // 
            reportDataSource2.Name = "DataSetInforme";
            reportDataSource2.Value = this.consultaGeneralEquiposBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Inventario_Hospital_La_Paz.Report1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(1, -1);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1548, 762);
            this.reportViewer1.TabIndex = 0;
            // 
            // consultaGeneralEquiposTableAdapter
            // 
            this.consultaGeneralEquiposTableAdapter.ClearBeforeFill = true;
            // 
            // ReporteEquipo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1297, 688);
            this.Controls.Add(this.reportViewer1);
            this.Name = "ReporteEquipo";
            this.Text = "ReporteEquipo";
            this.Load += new System.EventHandler(this.ReporteEquipo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.consultaGeneralEquiposBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdInventarioHospitalLaPazDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private bdInventarioHospitalLaPazDataSet bdInventarioHospitalLaPazDataSet;
        private System.Windows.Forms.BindingSource consultaGeneralEquiposBindingSource;
        private bdInventarioHospitalLaPazDataSetTableAdapters.ConsultaGeneralEquiposTableAdapter consultaGeneralEquiposTableAdapter;
    }
}