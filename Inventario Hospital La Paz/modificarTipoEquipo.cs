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
    public struct modifTipoEquipo
    {
        public int idTipoEquipo;
        public string nombreTipoEquipo;
        public string descripcion;
    }
    public partial class modificarTipoEquipo : Form
    {
        private menuGeneral menuGeneral;
        public modificarTipoEquipo(menuGeneral menuGeneral)
        {
            InitializeComponent();
            this.menuGeneral = menuGeneral;
        }

        private void tipo_equipoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
 

        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                tipoequipoBindingSource.RemoveFilter();
            }
            else
            {
                tipoequipoBindingSource.Filter = string.Format("nombre_tipo_equipo LIKE '%{0}%'", filtro);
            }
        }

        private void modificarTipoEquipo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.
            this.tipo_equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.tipo_equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            modifTipoEquipo enviado;
            if (e.RowIndex != -1)
            {
                enviado.idTipoEquipo = Convert.ToInt32(consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[0].Value);
                enviado.nombreTipoEquipo = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                enviado.descripcion = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();

                modificarTipoEquipo2 modificarTipoEquipo2 = new modificarTipoEquipo2(enviado);
                menuGeneral.MostrarFormulario(modificarTipoEquipo2);
            }
        }
        
    }
}
