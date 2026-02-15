using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventario_Hospital_La_Paz
{
    public partial class ReporteEquipo : Form
    {
        public ReporteEquipo()
        {
            InitializeComponent();
        }

        private void ReporteEquipo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos' Puede moverla o quitarla según sea necesario.
            this.consultaGeneralEquiposTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos);

            this.reportViewer1.RefreshReport();
        }
    }
}
