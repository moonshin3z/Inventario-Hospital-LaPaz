using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventario_Hospital_La_Paz
{
    public partial class eliminarEquipo2 : Form
    {
        int idequipo;
        public eliminarEquipo2(elimEquipo x)
        {
            InitializeComponent();
            idequipo = x.idequipo;
            txtUsuario.Text = x.usuario;
            txtFechaIngreso.Text = x.fechaIngreso.ToString();
            txtTipoEquipo.Text = x.tipoEquipo;
            txtMarca.Text = x.marca;
            txtDescripcion.Text = x.descripcion.ToString();
            txtmodelo.Text = x.modelo.ToString();
            txtSerie.Text = x.serie.ToString();
            txtActivoFijo.Text = x.activoFijo.ToString();
            txtEstado.Text = x.estado.ToString();
            txtUbicacionAnterior.Text = x.ubicacionAnterior.ToString();
            txtObservaciones.Text = x.observaciones.ToString();
            txtIPCPU.Text = x.IPEquipo.ToString();
            txtNombreCPU.Text = x.nombreCPU.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
            try
            {             
                if (MessageBox.Show("¿Está seguro de eliminar este equipo?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (this.equipoTableAdapter.eliminarEquipo(idequipo) == 1)
                    {
                        txtUsuario.Clear();
                        txtFechaIngreso.Clear();
                        txtTipoEquipo.Clear();
                        txtMarca.Clear();
                        txtEstado.Clear();
                        txtUbicacionAnterior.Clear();
                        txtDescripcion.Clear();
                        txtmodelo.Clear();
                        txtSerie.Clear();
                        txtActivoFijo.Clear();
                        txtObservaciones.Clear();
                        txtIPCPU.Clear();
                        txtNombreCPU.Clear();
                        MessageBox.Show("Equipo eliminado", "Confirmación de eliminación");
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

        private void equipoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.equipoBindingSource.EndEdit();

        }

        private void eliminarEquipo2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.equipo' Puede moverla o quitarla según sea necesario.
            this.equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioLaPaz1DataSet.equipo' Puede moverla o quitarla según sea necesario.

        }

        private void equipoBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.equipoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
