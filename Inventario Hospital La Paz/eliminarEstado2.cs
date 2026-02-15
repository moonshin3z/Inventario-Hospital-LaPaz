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
    public partial class eliminarEstado2 : Form
    {
        int idEstado;
        public eliminarEstado2(elimEstados x)
        {
            InitializeComponent();
            idEstado = x.idEstado;
            txtNombreEstado.Text = x.nombreEstado.ToString();
            txtDescripcionEstado.Text = x.descripcionEstado.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Está seguro de eliminar este estado?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (this.estadosTableAdapter.eliminarEstado(idEstado) == 1)
                    {

                        MessageBox.Show("Estado eliminado", "Confirmación de eliminación");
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

        private void estadosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.estadosBindingSource.EndEdit();

        }

        private void eliminarEstado2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.estados' Puede moverla o quitarla según sea necesario.
            this.estadosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.estados);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.estados' Puede moverla o quitarla según sea necesario.

        }

        private void estadosBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.estadosBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
