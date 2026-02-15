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
    public partial class menuUsuarios : Form
    {
        public menuUsuarios()
        {
            InitializeComponent();
        }
        public void MostrarFormulario(Form formHijo)
        {
            panelUsuarios.Controls.Clear();
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;
            panelUsuarios.Controls.Add(formHijo);
            panelUsuarios.Tag = formHijo;
            formHijo.Show();
        }
        private void lblEquipo_Click(object sender, EventArgs e)
        {
            insertarUsuario insertarUsuario = new insertarUsuario();
            MostrarFormulario(insertarUsuario);
        }

        private void lblModificarUsuario_Click(object sender, EventArgs e)
        {
            modificarUsuario modificarUsuario = new modificarUsuario(this);
            MostrarFormulario(modificarUsuario);
        }

        private void lblEliminarUsuario_Click(object sender, EventArgs e)
        {
            eliminarUsuario eliminarUsuario = new eliminarUsuario(this);
            MostrarFormulario (eliminarUsuario);
        }

        private void lblConsultaUsuario_Click(object sender, EventArgs e)
        {
            consultaUsuarios consultaUsuarios = new consultaUsuarios();
            MostrarFormulario(consultaUsuarios);
        }

        private void lblAgregarUsuario_MouseEnter(object sender, EventArgs e)
        {
            lblAgregarUsuario.BackColor = Color.AntiqueWhite;
            imagenAgreagr.BackColor = Color.AntiqueWhite;
        }

        private void lblAgregarUsuario_MouseLeave(object sender, EventArgs e)
        {
            lblAgregarUsuario.BackColor = Color.FromArgb(64,64,64);
            imagenAgreagr.BackColor = Color.FromArgb(64, 64, 64);
        }

        private void lblModificarUsuario_MouseEnter(object sender, EventArgs e)
        {
            lblModificarUsuario.BackColor = Color.AntiqueWhite;
            imagenModificar.BackColor = Color.AntiqueWhite;
        }

        private void lblModificarUsuario_MouseLeave(object sender, EventArgs e)
        {
            lblModificarUsuario.BackColor = Color.FromArgb(64, 64, 64);
            imagenModificar.BackColor = Color.FromArgb(64, 64, 64);
        }

        private void lblEliminarUsuario_MouseEnter(object sender, EventArgs e)
        {
            lblEliminarUsuario.BackColor = Color.AntiqueWhite;
            imagenEliminar.BackColor = Color.AntiqueWhite;
        }

        private void lblEliminarUsuario_MouseLeave(object sender, EventArgs e)
        {
            lblEliminarUsuario.BackColor = Color.FromArgb(64, 64, 64);
            imagenEliminar.BackColor = Color.FromArgb(64, 64, 64);
        }

        private void lblConsultaUsuario_MouseEnter(object sender, EventArgs e)
        {
            lblConsultaUsuario.BackColor = Color.AntiqueWhite;
            imagenConsulta.BackColor = Color.AntiqueWhite;
        }

        private void lblConsultaUsuario_MouseLeave(object sender, EventArgs e)
        {
            lblConsultaUsuario.BackColor = Color.FromArgb(64, 64, 64);
            imagenConsulta.BackColor = Color.FromArgb(64, 64, 64);
        }
    }
}
