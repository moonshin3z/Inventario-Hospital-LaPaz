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
    public partial class insertarUbicaciones : Form
    {

        public insertarUbicaciones()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombreUbicacion, descripcionUbicacion;
            try
            {
                nombreUbicacion = txtNombreUbicacion.Text;
                descripcionUbicacion = txtDescripcionUbicacion.Text;

                if (this.ubicacionesTableAdapter.insertarUbicacion(nombreUbicacion, descripcionUbicacion) == 1)
                {
                    MessageBox.Show("Ubicación registrada exitosamente", "Confirmación de registro");
                    txtNombreUbicacion.Clear();
                    txtDescripcionUbicacion.Clear();
                    txtNombreUbicacion.Focus();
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

        private void ubicacionesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.ubicacionesBindingSource.EndEdit();

        }

        private void insertarUbicaciones_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ubicaciones' Puede moverla o quitarla según sea necesario.
            this.ubicacionesTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ubicaciones);

        }

        private void ubicacionesBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.ubicacionesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
