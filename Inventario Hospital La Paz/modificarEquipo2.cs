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
    public partial class modificarEquipo2 : Form
    {
        string tipoequipo, marca, ubicacion, estado, usuario;
        int idequipo;

        private void button1_Click_1(object sender, EventArgs e)
        {
            string fecha, descripcion, modelo, serie, activoFijo, observaciones, ipcpu, nombrecpu;
            int idusuario, tipo, marca, estado, ubicacionAnterior;
            idusuario = Convert.ToInt32(cbxUsuario.SelectedValue);
            ipcpu = "";
            nombrecpu = "";
            fecha = txtfechaIngreso.Text;
            descripcion = txtDescripcion.Text;
            modelo = txtmodelo.Text;
            serie = txtSerie.Text;
            activoFijo = txtActivoFijo.Text;
            observaciones = txtObservaciones.Text;
            tipo = Convert.ToInt32(cbxTipoEquipo.SelectedValue);
            marca = Convert.ToInt32(cbxMarcaEquipo.SelectedValue);
            estado = Convert.ToInt32(cbxEstado.SelectedValue);
            ubicacionAnterior = Convert.ToInt32(cbxUbicacionAnterior.SelectedValue);

            try
            {


                if (cbxTipoEquipo.Text == "CPU")
                {
                    ipcpu = txtIPCPU.Text;
                    nombrecpu = txtNombreCPU.Text;
                }
                else
                {
                    ipcpu = "";
                    nombrecpu = "";
                }
                if (MessageBox.Show("¿Está seguro de modificar este equipo?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (this.equipoTableAdapter.modificarEquipo(idusuario, fecha, tipo, marca, descripcion, modelo, serie, ipcpu, activoFijo, nombrecpu, estado, ubicacionAnterior, observaciones, idequipo) == 1)
                    {
                        txtDescripcion.Clear();
                        txtmodelo.Clear();
                        txtSerie.Clear();
                        txtActivoFijo.Clear();
                        txtObservaciones.Clear();
                        txtIPCPU.Clear();
                        txtNombreCPU.Clear();
                        MessageBox.Show("Equipo actualizado", "Confirmación de modificación");
                    }
                    else
                        MessageBox.Show("Hubo un error con la modificación", "Confirmación de modificación");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cbxTipoEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxTipoEquipo.Text == "CPU")
            {
                txtIPCPU.Visible = true;
                txtNombreCPU.Visible = true;
                lblIPCPU.Visible = true;
                lblNombreCPU.Visible = true;
            }
            else
            {
                txtIPCPU.Visible = false;
                txtNombreCPU.Visible = false;
                lblIPCPU.Visible = false;
                lblNombreCPU.Visible = false;
                txtIPCPU.Clear();
                txtNombreCPU.Clear();
            }
        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void nombreTipoEquipoToolStripButton_Click(object sender, EventArgs e)
        {
        

        }

        public modificarEquipo2(modifEquipo x)
        {
            InitializeComponent();
         
            idequipo = x.idequipo;
            usuario = x.usuario;
            txtfechaIngreso.Text = x.fechaIngreso.ToString();
            tipoequipo = x.tipoEquipo;
            marca = x.marca;
            txtDescripcion.Text = x.descripcion.ToString();
            txtmodelo.Text = x.modelo.ToString();
            txtSerie.Text = x.serie.ToString();
            txtActivoFijo.Text = x.activoFijo.ToString();
            estado = x.estado;
            ubicacion = x.ubicacionAnterior;
            txtObservaciones.Text = x.observaciones.ToString();
            txtIPCPU.Text = x.IPEquipo.ToString();
            txtNombreCPU.Text = x.nombreCPU.ToString();
        }
        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void modificarEquipo2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ubicaciones' Puede moverla o quitarla según sea necesario.
            this.ubicacionesTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ubicaciones);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.estados' Puede moverla o quitarla según sea necesario.
            this.estadosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.estados);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.marcas' Puede moverla o quitarla según sea necesario.
            this.marcasTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.marcas);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.usuarios' Puede moverla o quitarla según sea necesario.
            this.usuariosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.usuarios);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.
            this.tipo_equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.tipo_equipo);
            if (cbxTipoEquipo.Text == "CPU")
            {
                txtIPCPU.Visible = true;
                txtNombreCPU.Visible = true;
                lblIPCPU.Visible = true;
                lblNombreCPU.Visible = true;
            }
            else
            {
                txtIPCPU.Visible = false;
                txtNombreCPU.Visible = false;
                lblIPCPU.Visible = false;
                lblNombreCPU.Visible = false;
                txtIPCPU.Clear();
                txtNombreCPU.Clear();
            }
        }

        
       
       
     
    }
}
