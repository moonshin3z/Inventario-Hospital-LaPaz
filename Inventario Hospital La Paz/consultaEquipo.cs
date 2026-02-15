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
    public partial class consultaEquipo : Form
    {
        public consultaEquipo()
        {
            InitializeComponent();
        }

        private void consultaEquipo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.equipo' Puede moverla o quitarla según sea necesario.
            this.equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos' Puede moverla o quitarla según sea necesario.
            this.consultaGeneralEquiposTableAdapter1.Fill(this.bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos);

        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            if (radioButtonID.Checked)
                consultaGeneralEquiposTableAdapter1.consultaIdEquipo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, Convert.ToInt32(txtBuscar.Text));
            else if (radioButtonUsuario.Checked)
                consultaGeneralEquiposTableAdapter1.consultaUsuario(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonFechaIngreso.Checked)
                consultaGeneralEquiposTableAdapter1.consultaFechaIngreso(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonTipoEquipo.Checked)
                consultaGeneralEquiposTableAdapter1.consultaTipoEquipo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonMarca.Checked)
                consultaGeneralEquiposTableAdapter1.consultaMarca(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonModelo.Checked)
                consultaGeneralEquiposTableAdapter1.consultaModelo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonSerie.Checked)
                consultaGeneralEquiposTableAdapter1.consultaSerie(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonActivoFijo.Checked)
                consultaGeneralEquiposTableAdapter1.consultaActivoFijo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonIPCPU.Checked)
                consultaGeneralEquiposTableAdapter1.consultaIPCPU(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonNombreCPU.Checked)
                consultaGeneralEquiposTableAdapter1.consultaNombreEquipo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "% " + txtBuscar.Text + "%");
            else if (radioButtonEstado.Checked)
                consultaGeneralEquiposTableAdapter1.consultaEstado(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonUbicacion.Checked)
                consultaGeneralEquiposTableAdapter1 .consultaUbicacion(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void radioButtonFechaIngreso_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
