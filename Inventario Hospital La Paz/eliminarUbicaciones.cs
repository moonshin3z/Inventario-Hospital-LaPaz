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

    public struct elimUbicaciones
    {
        public int idUbicacion;
        public string nombreUbicacion;
        public string descripcionUbicacion;
    }
    public partial class eliminarUbicaciones : Form
    {
        private menuGeneral menuGeneral;
        public eliminarUbicaciones(menuGeneral menuGeneral)
        {
            InitializeComponent();
            this.menuGeneral = menuGeneral;

        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                ubicacionesBindingSource.RemoveFilter();
            }
            else
            {
                ubicacionesBindingSource.Filter = string.Format("nombre_ubicacion LIKE '%{0}%'", filtro);
            }
        }

        private void eliminarUbicaciones_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ubicaciones' Puede moverla o quitarla según sea necesario.
            this.ubicacionesTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ubicaciones);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.ubicaciones' Puede moverla o quitarla según sea necesario.

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            elimUbicaciones enviado;
            if (e.RowIndex != -1)
            {
                enviado.idUbicacion = Convert.ToInt32(consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[0].Value);
                enviado.nombreUbicacion = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                enviado.descripcionUbicacion = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();

                eliminarUbicaciones2 eliminarUbicaciones2 = new eliminarUbicaciones2(enviado);
                menuGeneral.MostrarFormulario(eliminarUbicaciones2);
            }
        }
    }
}
