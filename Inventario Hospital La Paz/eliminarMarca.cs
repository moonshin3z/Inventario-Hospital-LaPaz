using System;
using Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters;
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
    public struct elimMarcas
    {
        public int idMarca;
        public string nombreMarca;
        public string descripcionMarca;
    }
    public partial class eliminarMarca : Form
    {
        private menuGeneral menuGeneral;
        public eliminarMarca(menuGeneral menuGeneral)
        {
            InitializeComponent();
            this.menuGeneral = menuGeneral;
        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                marcasBindingSource.RemoveFilter();
            }
            else
            {
                marcasBindingSource.Filter = string.Format("nombre_marca LIKE '%{0}%'", filtro);
            }

        }

        private void eliminarMarca_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.marcas' Puede moverla o quitarla según sea necesario.
            this.marcasTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.marcas);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.marcas' Puede moverla o quitarla según sea necesario.

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            elimMarcas enviado;
            if(e.RowIndex != -1)
            {
                enviado.idMarca = Convert.ToInt32(consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[0].Value);
                enviado.nombreMarca = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                enviado.descripcionMarca = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();

                eliminarMarca2 eliminarMarca2 = new eliminarMarca2(enviado);
                menuGeneral.MostrarFormulario(eliminarMarca2);
            }
        }
    }
}
