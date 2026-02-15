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
    public struct modifUsuario
    {
        public int idUsuario;
        public string usuario;
        public string nombreUsuario;
        public string contraseña;
    }
    public partial class modificarUsuario : Form
    {
        private menuUsuarios menuUsuarios;
        public modificarUsuario(menuUsuarios menuUsuarios)
        {
            InitializeComponent();
            this.menuUsuarios = menuUsuarios;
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

        private void modificarUsuario_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.usuarios' Puede moverla o quitarla según sea necesario.
            this.usuariosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.usuarios);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.usuarios' Puede moverla o quitarla según sea necesario.

        }

        private void consultaGeneralEquiposDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            modifUsuario enviado;
            if (e.RowIndex != -1)
            {
                enviado.idUsuario = Convert.ToInt32(consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[0].Value);
                enviado.usuario = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                enviado.nombreUsuario = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();
                enviado.contraseña = consultaGeneralEquiposDataGridView.Rows[e.RowIndex].Cells[3].Value.ToString();

                modificarUsuario2 modificarUsuario2 = new modificarUsuario2(enviado);
                menuUsuarios.MostrarFormulario(modificarUsuario2);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void usuariosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.usuariosBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
