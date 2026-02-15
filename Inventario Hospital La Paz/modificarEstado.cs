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
    public struct modifEstados
    {
        public int idEstado;
        public string nombreEstado;
        public string descripcionEstado;
    }
    public partial class modificarEstado : Form
    {
        private menuGeneral menuGeneral;
        public modificarEstado(menuGeneral menuGeneral)
        {
            InitializeComponent();
            this.menuGeneral = menuGeneral;
        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                estadosBindingSource.RemoveFilter();
            }
            else
            {
                estadosBindingSource.Filter = string.Format("nombre_estado LIKE '%{0}%'", filtro);
            }
        }

        private void modificarEstado_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.estados' Puede moverla o quitarla según sea necesario.
            this.estadosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.estados);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.estados' Puede moverla o quitarla según sea necesario.

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            modifEstados enviado;
            if (e.RowIndex != -1)
            {
                enviado.idEstado = Convert.ToInt32(consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[0].Value);
                enviado.nombreEstado = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                enviado.descripcionEstado = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();

                modificarEstado2 modificarEstado2 = new modificarEstado2(enviado);
                menuGeneral.MostrarFormulario(modificarEstado2);
            }
        }
    }
}
