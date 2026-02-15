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
    public struct elimEquipo
    {
        public int idequipo;
        public string usuario;
        public string fechaIngreso;
        public string tipoEquipo;
        public string marca;
        public string descripcion;
        public string modelo;
        public string serie;
        public string activoFijo;
        public string IPEquipo;
        public string nombreCPU;
        public string estado;
        public string ubicacionAnterior;
        public string observaciones;
    }
    public partial class eliminarEquipo : Form
    {
        private menuGeneral menuGeneral;
        int idusuario;
        string nombreUsuario;
        public eliminarEquipo(pasarNombre x, menuGeneral menuGeneral)
        {
            InitializeComponent();
            idusuario = x.idusuario;
            nombreUsuario = x.nombreUsuario;
            this.menuGeneral = menuGeneral;
        }

        private void eliminarEquipo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos' Puede moverla o quitarla según sea necesario.
            this.consultaGeneralEquiposTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos' Puede moverla o quitarla según sea necesario.
            this.consultaGeneralEquiposTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos);



        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            if (radioButtonID.Checked)
                consultaGeneralEquiposTableAdapter.consultaIdEquipo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, Convert.ToInt32(txtBuscar.Text));
            else if (radioButtonUsuario.Checked)
                consultaGeneralEquiposTableAdapter.consultaUsuario(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonFechaIngreso.Checked)
                consultaGeneralEquiposTableAdapter.consultaFechaIngreso(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonTipoEquipo.Checked)
                consultaGeneralEquiposTableAdapter.consultaTipoEquipo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonMarca.Checked)
                consultaGeneralEquiposTableAdapter.consultaMarca(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonModelo.Checked) 
                consultaGeneralEquiposTableAdapter.consultaModelo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonSerie.Checked)
                consultaGeneralEquiposTableAdapter.consultaSerie(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonActivoFijo.Checked)
                consultaGeneralEquiposTableAdapter.consultaActivoFijo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonIPCPU.Checked)
                consultaGeneralEquiposTableAdapter.consultaIPCPU(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonNombreCPU.Checked)
                consultaGeneralEquiposTableAdapter.consultaNombreEquipo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "% " + txtBuscar.Text + "%");
            else if (radioButtonEstado.Checked)
                consultaGeneralEquiposTableAdapter.consultaNombreEquipo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");
            else if (radioButtonUbicacion.Checked)
                consultaGeneralEquiposTableAdapter.consultaNombreEquipo(bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos, "%" + txtBuscar.Text + "%");

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            elimEquipo enviado;
            if (e.RowIndex != -1)
            {
                enviado.idequipo = Convert.ToInt32(consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[0].Value);
                enviado.usuario = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                enviado.fechaIngreso = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();
                enviado.tipoEquipo = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[3].Value.ToString();
                enviado.marca = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[4].Value.ToString();
                enviado.descripcion = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[5].Value.ToString();
                enviado.modelo = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[6].Value.ToString();
                enviado.serie = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[7].Value.ToString();
                enviado.activoFijo = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[8].Value.ToString();
                enviado.IPEquipo = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[9].Value.ToString();
                enviado.nombreCPU = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[10].Value.ToString();
                enviado.estado = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[11].Value.ToString();
                enviado.ubicacionAnterior = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[12].Value.ToString();
                enviado.observaciones = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[13].Value.ToString();

                eliminarEquipo2 eliminarEquipo2 = new eliminarEquipo2(enviado); 
                menuGeneral.MostrarFormulario(eliminarEquipo2);

            }
        }
    }
}
