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
    public partial class insertarUsuario : Form
    {
        public insertarUsuario()
        {
            InitializeComponent();
        }

        private void insertarUsuario_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.usuarios' Puede moverla o quitarla según sea necesario.
            this.usuariosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.usuarios);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.usuarios' Puede moverla o quitarla según sea necesario.

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int codigousuario;
                string usuario, nombreusuario, contraseña;
                codigousuario = Convert.ToInt16(txtIDusuario.Text);
                usuario = txtusuario.Text;
                nombreusuario = txtnombreusuario.Text;
                contraseña = txtcontraseña.Text;
                if(this.usuariosTableAdapter.insertarUsuario(codigousuario, usuario, nombreusuario, contraseña)==1)
                {
                    MessageBox.Show("Nuevo usuario creado", "Confirmación de registro");
                    txtIDusuario.Clear();
                    txtusuario.Clear();
                    txtnombreusuario.Clear();
                    txtcontraseña.Clear();
                    txtIDusuario.Focus();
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

        private void usuariosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.usuariosBindingSource.EndEdit();

        }

        private void usuariosBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.usuariosBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
