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
    public partial class eliminarTipoEquipo2 : Form
    {
        int idTipoEquipo;
        public eliminarTipoEquipo2(elimTipoEquipo x)
        {
            InitializeComponent();
            idTipoEquipo = x.idTipoEquipo;
            txtNombreTipoEquipo.Text = x.nombreTipoEquipo.ToString();
            txtDescripcionTipoEquipo.Text = x.descripcion.ToString();
        }

        private void eliminarTipoEquipo2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.
            this.tipo_equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.tipo_equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Está seguro de eliminar este tipo de equipo?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (this.tipo_equipoTableAdapter.eliminarTipoEquipo(idTipoEquipo) == 1)
                    {

                        MessageBox.Show("Tipo de equipo eliminado", "Confirmación de eliminación");
                    }
                    else
                        MessageBox.Show("Hubo un error con la eliminación", "Confirmación de eliminación");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void tipo_equipoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tipo_equipoBindingSource.EndEdit();

        }

        private void tipo_equipoBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.tipo_equipoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
