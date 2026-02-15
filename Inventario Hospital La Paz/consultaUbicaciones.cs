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
    public partial class consultaUbicaciones : Form
    {
        public consultaUbicaciones()
        {
            InitializeComponent();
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

        private void ubicacionesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.ubicacionesBindingSource.EndEdit();

        }

        private void consultaUbicaciones_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ubicaciones' Puede moverla o quitarla según sea necesario.
            this.ubicacionesTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ubicaciones);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.ubicaciones' Puede moverla o quitarla según sea necesario.

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
