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
    public partial class eliminarUsuario2 : Form
    {
        int idUsuario;
        public eliminarUsuario2(elimUsuario x)
        {
            InitializeComponent();
            idUsuario = x.idUsuario;
            txtIDusuario.Text = x.idUsuario.ToString();
            txtnombreusuario.Text  = x.nombreUsuario.ToString();
            txtusuario.Text = x.usuario.ToString();
            txtcontraseña.Text = x.contraseña.ToString();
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
                if (MessageBox.Show("¿Está seguro de que quiere eliminar este usuario?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (this.usuariosTableAdapter.eliminarUsuario(idUsuario) == 1)
                    {
                        MessageBox.Show("Usuario eliminado", "Confirmación de eliminación");
                        txtIDusuario.Clear();
                        txtusuario.Clear();
                        txtnombreusuario.Clear();
                        txtcontraseña.Clear();
                        txtIDusuario.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Hubo un error con la eliminación", "Confirmación de eliminación");
                    }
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
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }

        private void eliminarUsuario2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.usuarios' Puede moverla o quitarla según sea necesario.
            this.usuariosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.usuarios);

        }
    }
}
