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
    public partial class eliminarMarca2 : Form
    {
        int idMarca;
        public eliminarMarca2(elimMarcas x)
        {
            InitializeComponent();
            idMarca = x.idMarca;
            txtNombreMarca.Text = x.nombreMarca.ToString();
            txtDescripcionMarca.Text = x.descripcionMarca.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Está seguro de eliminar esta marca?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (this.marcasTableAdapter.eliminarMarca(idMarca) == 1)
                    {
                       
                        MessageBox.Show("Marca eliminada", "Confirmación de eliminación");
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

        private void marcasBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.marcasBindingSource.EndEdit();

        }

        private void eliminarMarca2_Load(object sender, EventArgs e)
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
