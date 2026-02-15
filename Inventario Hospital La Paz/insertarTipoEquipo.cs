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
    public partial class insertarTipoEquipo : Form
    {
        public insertarTipoEquipo()
        {
            InitializeComponent();
        }

        private void tipo_equipoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tipo_equipoBindingSource.EndEdit();

        }

        private void insertarTipoEquipo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.
            this.tipo_equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.tipo_equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombreTipoEquipo, descripcionTipoEquipo;
            try
            {
                nombreTipoEquipo = txtNombreTipoEquipo.Text;
                descripcionTipoEquipo = txtDescripcionTipoEquipo.Text;

                if(this.tipo_equipoTableAdapter.insertarTipoEquipo(nombreTipoEquipo, descripcionTipoEquipo)==1)
                {
                    MessageBox.Show("Tipo de equipo registrado exitosamente", "Confirmación de registro");
                    txtNombreTipoEquipo.Clear();
                    txtDescripcionTipoEquipo.Clear();
                    txtNombreTipoEquipo.Focus();
                }
                else
                {
                    MessageBox.Show("Hubo un error con el registro", "Confirmación de registro");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void tipo_equipoBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.tipo_equipoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
