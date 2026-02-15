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
    public partial class consultaMarca : Form
    {
        public consultaMarca()
        {
            InitializeComponent();
        }

        private void consultaMarca_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.marcas' Puede moverla o quitarla según sea necesario.
            this.marcasTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.marcas);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.marcas' Puede moverla o quitarla según sea necesario.

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
    }
}
