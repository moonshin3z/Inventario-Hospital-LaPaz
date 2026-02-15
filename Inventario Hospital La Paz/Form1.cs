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
    public struct pasarNombre
    {
        public string nombreUsuario;
        public int idusuario;
    }
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.usuarios' Puede moverla o quitarla según sea necesario.
            this.usuariosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.usuarios);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.usuarios' Puede moverla o quitarla según sea necesario.
            txtUsuario.Text = "";
            txtUsuario.Text = "Usuario";
            txtUsuario.ForeColor = Color.Gray;
            txtContraseña.Text = "";
            txtContraseña.Text = "Contraseña";
            txtContraseña.ForeColor = Color.Gray;
        }

        private void usuariosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.usuariosBindingSource.EndEdit();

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

        private void button2_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;
            pasarNombre enviado;
            try
            {
                if (this.usuariosTableAdapter.verificarUsuario(usuario, contraseña) == 1)
                {
                    var idusuario = usuariosTableAdapter.idUsuario(usuario, contraseña);
                    var nombreUsuario = usuariosTableAdapter.nombreUsuario(usuario, contraseña);
                    enviado.nombreUsuario = nombreUsuario;
                    enviado.idusuario = Convert.ToInt32(idusuario);           
                    MessageBox.Show("Acceso correcto", "Usuario");
                    menuGeneral menuGeneral = new menuGeneral(enviado);
                    menuGeneral.Show();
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

        private void txtContraseña_Enter(object sender, EventArgs e)
        {
            if (txtContraseña.Text == "Contraseña")
            {
                txtContraseña.Text = "";
                txtContraseña.ForeColor = Color.Black;
                txtContraseña.PasswordChar = '*';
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

        private void button1_Click(object sender, EventArgs e)
        {
            ingresoUsuariosAdmin ingresoUsuariosAdmin = new ingresoUsuariosAdmin();
            ingresoUsuariosAdmin.ShowDialog();
            this.Close();
        }

        private void pictureBox5_MouseDown(object sender, MouseEventArgs e)
        {
            pictureBox5.Image = Inventario_Hospital_La_Paz.Properties.Resources.view;
            txtContraseña.PasswordChar = '\0';
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_MouseUp(object sender, MouseEventArgs e)
        {
            pictureBox5.Image = Inventario_Hospital_La_Paz.Properties.Resources.hide;
            if (txtContraseña.Text != "Contraseña")
            txtContraseña.PasswordChar = '*';
        }

        private void usuariosBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.usuariosBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
