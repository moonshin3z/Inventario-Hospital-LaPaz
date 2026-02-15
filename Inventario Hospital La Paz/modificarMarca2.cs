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
    public partial class modificarMarca2 : Form
    {
        int idMarca;
        public modificarMarca2(modifMarcas x)
        {
            InitializeComponent();
            idMarca = x.idMarca;
            txtNombreMarca.Text = x.nombreMarca.ToString();
            txtDescripcionMarca.Text = x.descripcionMarca.ToString();
        }

        private void modificarMarca2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.marcas' Puede moverla o quitarla según sea necesario.
            this.marcasTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.marcas);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombreMarca;
            string descripcionMarca;

            try
            {
                nombreMarca = txtNombreMarca.Text;
                descripcionMarca = txtDescripcionMarca.Text;

                if(MessageBox.Show("¿Está seguro de que quiere modificar esta marca?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                { 
                if (this.marcasTableAdapter.modificarMarca(nombreMarca, descripcionMarca, idMarca) == 1)
                {
                    MessageBox.Show("Marca modificada exitosamente", "Confirmación de modificación");
                    txtNombreMarca.Clear();
                    txtDescripcionMarca.Clear();
                   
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

        private void marcasBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.marcasBindingSource.EndEdit();

        }

        private void marcasBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.marcasBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
