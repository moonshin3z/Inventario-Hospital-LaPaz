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
    public struct modifMarcas
    {
        public int idMarca;
        public string nombreMarca;
        public string descripcionMarca;
    }
    public partial class modificarMarca : Form
    {
        private menuGeneral menuGeneral;
        public modificarMarca(menuGeneral menuGeneral)
        {
            InitializeComponent();
            this.menuGeneral = menuGeneral;
        }

        private void modificarMarca_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.marcas' Puede moverla o quitarla según sea necesario.
            this.marcasTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.marcas);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.marcas' Puede moverla o quitarla según sea necesario.

        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();

            if(string.IsNullOrEmpty(filtro))
            {
                marcasBindingSource.RemoveFilter();
            }
            else
            {
                marcasBindingSource.Filter = string.Format("nombre_marca LIKE '%{0}%'", filtro);
            }
        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            modifMarcas enviado;
            if(e.RowIndex != -1)
            {
                enviado.idMarca = Convert.ToInt32(consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[0].Value);
                enviado.nombreMarca = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                enviado.descripcionMarca = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();

                modificarMarca2 modificarMarca2 = new modificarMarca2(enviado);
                menuGeneral.MostrarFormulario(modificarMarca2);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
