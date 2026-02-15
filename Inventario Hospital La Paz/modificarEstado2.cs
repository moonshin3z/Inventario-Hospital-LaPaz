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
    public partial class modificarEstado2 : Form
    {
        int idEstado;
        public modificarEstado2(modifEstados x)
        {
            InitializeComponent();
            idEstado = x.idEstado;
            txtNombreEstado.Text = x.nombreEstado.ToString();
            txtDescripcionEstado.Text = x.descripcionEstado.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombreEstado;
            string descripcionEstado;

            try
            {
                nombreEstado = txtNombreEstado.Text;
                descripcionEstado = txtDescripcionEstado.Text;

                if (MessageBox.Show("¿Está seguro de que quiere modificar este estado?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (this.estadosTableAdapter.modificarEstado(nombreEstado, descripcionEstado, idEstado) == 1)
                    {
                        MessageBox.Show("Estado modificado exitosamente", "Confirmación de modificación");
                        txtNombreEstado.Clear();
                        txtDescripcionEstado.Clear();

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

        private void estadosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.estadosBindingSource.EndEdit();

        }

        private void modificarEstado2_Load(object sender, EventArgs e)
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
