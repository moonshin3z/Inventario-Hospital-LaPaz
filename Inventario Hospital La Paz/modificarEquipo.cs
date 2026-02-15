using Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters;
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
    
    public struct modifEquipo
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
    public partial class modificarEquipo : Form
    {
        private menuGeneral menuGeneral;
        int idusuario;
        string nombreUsuario;
        public modificarEquipo(pasarNombre x, menuGeneral menuGeneral)
        {
            InitializeComponent();
            idusuario = x.idusuario;
            nombreUsuario = x.nombreUsuario;
            this.menuGeneral = menuGeneral;
        }

        private void modificarEquipo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos' Puede moverla o quitarla según sea necesario.
            this.consultaGeneralEquiposTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ConsultaGeneralEquipos);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.equipo' Puede moverla o quitarla según sea necesario.
            this.equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.marcas' Puede moverla o quitarla según sea necesario.
 

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            modifEquipo enviado;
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

                modificarEquipo2 modificarEquipo2 = new modificarEquipo2(enviado);
                menuGeneral.MostrarFormulario(modificarEquipo2);
               
            }
        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            if (radioButtonID.Checked)
                BuscarElementos("id_equipo");
            else if (radioButtonUsuario.Checked)
                BuscarElementos("nombre_usuario");
            else if (radioButtonFechaIngreso.Checked)
                BuscarElementos("fecha_ingreso");
            else if (radioButtonTipoEquipo.Checked)
                BuscarElementos("nombre_tipo_equipo");
            else if (radioButtonMarca.Checked)
                BuscarElementos("nombre_marca");
            else if (radioButtonModelo.Checked)
                BuscarElementos("modelo");
            else if (radioButtonSerie.Checked)
                BuscarElementos("serie");
            else if (radioButtonActivoFijo.Checked)
                BuscarElementos("activo_fijo");
            else if (radioButtonIPCPU.Checked)
                BuscarElementos("ip_equipo");
            else if (radioButtonNombreCPU.Checked)
                BuscarElementos("nombre_equipo");
            else if (radioButtonEstado.Checked)
                BuscarElementos("nombre_estado");
            else if (radioButtonUbicacion.Checked)
                BuscarElementos("nombre_ubicacion");

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }
        private void BuscarElementos(string parametro)
        { 
        string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                consultaGeneralEquiposBindingSource.RemoveFilter();
            }
            else
            {
                consultaGeneralEquiposBindingSource.Filter = string.Format(parametro+" LIKE '%{0}%'", filtro);
            }
        }

        private void equipoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.equipoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
