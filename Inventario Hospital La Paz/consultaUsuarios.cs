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
    public partial class consultaUsuarios : Form
    {
        public consultaUsuarios()
        {
            InitializeComponent();
        }

        private void consultaUsuarios_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.usuarios' Puede moverla o quitarla según sea necesario.
            this.usuariosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.usuarios);

        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            if (radioButton1.Checked)
            {
                if (string.IsNullOrEmpty(filtro))
                {
                    usuariosBindingSource.RemoveFilter();
                }
                else
                {
                    usuariosBindingSource.Filter = string.Format("usuario LIKE '%{0}%'", filtro);
                }
            }
            else if (radioButton2.Checked)
            {
                if (string.IsNullOrEmpty(filtro))
                {
                    usuariosBindingSource.RemoveFilter();
                }
                else
                {
                    usuariosBindingSource.Filter = string.Format("nombre_usuario LIKE '%{0}%'", filtro);
                }
            }
        }
    }
}
