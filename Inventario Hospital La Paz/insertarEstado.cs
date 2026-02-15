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
    public partial class insertarEstado : Form
    {
        public insertarEstado()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombreEstado;
            string descripcionEstado;

            try
            {
                nombreEstado = txtNombreEstado.Text;
                descripcionEstado = txtDescripcionEstado.Text;

                if (this.estadosTableAdapter.insertarEstado(nombreEstado, descripcionEstado) == 1)
                {
                    MessageBox.Show("Estado registrado exitosamente", "Confirmación de registro");
                    txtNombreEstado.Clear();
                    txtDescripcionEstado.Clear();
                    txtNombreEstado.Focus();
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

        private void estadosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.estadosBindingSource.EndEdit();

        }

        private void insertarEstado_Load(object sender, EventArgs e)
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
