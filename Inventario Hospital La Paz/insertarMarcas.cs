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
    public partial class insertarMarcas : Form
    {
        public insertarMarcas()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombreMarca;
            string descripcionMarca;

            try
            {
                nombreMarca = txtNombreMarca.Text;
                descripcionMarca = txtDescripcionMarca.Text;

                if (this.marcasTableAdapter.insertarMarca(nombreMarca, descripcionMarca) == 1)
                {
                    MessageBox.Show("Marca registrada exitosamente", "Confirmación de registro");
                    txtNombreMarca.Clear();
                    txtDescripcionMarca.Clear();
                    txtNombreMarca.Focus();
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

        private void marcasBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.marcasBindingSource.EndEdit();

        }

        private void insertarMarcas_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.marcas' Puede moverla o quitarla según sea necesario.
            this.marcasTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.marcas);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.marcas' Puede moverla o quitarla según sea necesario.

        }

        private void marcasBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.marcasBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
