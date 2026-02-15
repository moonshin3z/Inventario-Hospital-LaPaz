using Inventario_Hospital_La_Paz.bdInventarioHospitalLaPazDataSetTableAdapters;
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
    public partial class ingresoUsuariosAdmin : Form
    {
        public ingresoUsuariosAdmin()
        {
            InitializeComponent();
        }

        private void ingresoUsuariosAdmin_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.usuario_administrador' Puede moverla o quitarla según sea necesario.
            this.usuario_administradorTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.usuario_administrador);
            txtUsuario.Text = "";
            txtUsuario.Text = "Usuario";
            txtUsuario.ForeColor = Color.Gray;
            txtContraseña.Text = "";
            txtContraseña.Text = "Contraseña";
            txtContraseña.ForeColor = Color.Gray;
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                txtUsuario.Text = "Usuario";
                txtUsuario.ForeColor = Color.Gray;
            }
        }

        private void txtUsuario_Enter(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "Usuario")
            {
                txtUsuario.Text = "";
                txtUsuario.ForeColor = Color.Black;
            }

        }

        private void txtContraseña_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                txtContraseña.PasswordChar = '\0';
                txtContraseña.Text = "Contraseña";
                txtContraseña.ForeColor = Color.Gray;
            }
        }

        private void txtContraseña_Enter(object sender, EventArgs e)
        {
            if (txtContraseña.Text == "Contraseña")
            {
                txtContraseña.Text = "";
                txtContraseña.ForeColor = Color.Black;
                txtContraseña.PasswordChar = '*';
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string usuarioAdmin = txtUsuario.Text;
            string contraseñaAdmin = txtContraseña.Text;
            try
            {
                if (this.usuario_administradorTableAdapter.verificarUsuarioAdmin(usuarioAdmin, contraseñaAdmin) == 1)
                {
                  
                    MessageBox.Show("Bienvenido/a");
                    menuUsuarios menuUsuarios = new menuUsuarios();
                    menuUsuarios.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Usuario y/o contraseña incorrectos");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void usuario_administradorBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.usuario_administradorBindingSource.EndEdit();

        }

        private void pictureBox5_MouseUp(object sender, MouseEventArgs e)
        {
            pictureBox5.Image = Inventario_Hospital_La_Paz.Properties.Resources.hide;
            if (txtContraseña.Text != "Contraseña")
                txtContraseña.PasswordChar = '*';
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_MouseDown(object sender, MouseEventArgs e)
        {
            pictureBox5.Image = Inventario_Hospital_La_Paz.Properties.Resources.view;
            txtContraseña.PasswordChar = '\0';
        }

        private void usuario_administradorBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.usuario_administradorBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
