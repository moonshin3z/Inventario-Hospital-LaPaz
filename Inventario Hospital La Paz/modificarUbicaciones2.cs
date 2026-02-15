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
    public partial class modificarUbicaciones2 : Form
    {
        int idUbicacion;
        public modificarUbicaciones2(modifUbicaciones x)
        {
            InitializeComponent();
            idUbicacion = x.idUbicacion;
            txtNombreUbicacion.Text = x.nombreUbicacion.ToString();
            txtDescripcionUbicacion.Text = x.descripcionUbicacion.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombreUbicacion;
            string descripcionUbicacion;

            try
            {
                nombreUbicacion = txtNombreUbicacion.Text;
                descripcionUbicacion = txtDescripcionUbicacion.Text;

                if (MessageBox.Show("¿Está seguro de que quiere modificar esta ubicación?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (this.ubicacionesTableAdapter.modificarUbicacion(nombreUbicacion, descripcionUbicacion, idUbicacion) == 1)
                    {
                        MessageBox.Show("Ubicación modificada exitosamente", "Confirmación de modificación");
                        txtNombreUbicacion.Clear();
                        txtDescripcionUbicacion.Clear();
                        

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

        private void ubicacionesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.ubicacionesBindingSource.EndEdit();

        }

        private void modificarUbicaciones2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ubicaciones' Puede moverla o quitarla según sea necesario.
            this.ubicacionesTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ubicaciones);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.ubicaciones' Puede moverla o quitarla según sea necesario.

        }

        private void ubicacionesBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.ubicacionesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
