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
    public partial class modificarTipoEquipo2 : Form
    {
        int idTipoEquipo;
        public modificarTipoEquipo2(modifTipoEquipo x)
        {
            InitializeComponent();
            idTipoEquipo = x.idTipoEquipo;
            txtNombreTipoEquipo.Text = x.nombreTipoEquipo.ToString();
            txtDescripcionTipoEquipo.Text = x.descripcion.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombreTipoEquipo, descripcionTipoEquipo;
            try
            {
                nombreTipoEquipo = txtNombreTipoEquipo.Text;
                descripcionTipoEquipo = txtDescripcionTipoEquipo.Text;
                if(MessageBox.Show("¿Está seguro que desea modificar este tipo de equipo?", "Modificar", MessageBoxButtons.YesNo)== DialogResult.Yes)
                { 
                if (this.tipo_equipoTableAdapter.modificarTipoEquipo(nombreTipoEquipo, descripcionTipoEquipo, idTipoEquipo) == 1)
                {
                    MessageBox.Show("Tipo de equipo modificado exitosamente", "Confirmación de modificación");
                }
                else
                {
                    MessageBox.Show("Hubo un error con la modificación", "Confirmación de modificación");
                }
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

        private void modificarTipoEquipo2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.
            this.tipo_equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.tipo_equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.

        }

        private void tipo_equipoBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.tipo_equipoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
