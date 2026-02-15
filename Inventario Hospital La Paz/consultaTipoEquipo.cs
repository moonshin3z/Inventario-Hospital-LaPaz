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
    public partial class consultaTipoEquipo : Form
    {
        public consultaTipoEquipo()
        {
            InitializeComponent();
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

        private void consultaTipoEquipo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.
            this.tipo_equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.tipo_equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.
            this.tipo_equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.tipo_equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
