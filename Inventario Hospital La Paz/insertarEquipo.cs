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
    public partial class insertarEquipo : Form
    {
        string usuario;
        int codigousuario;
        public insertarEquipo(pasarNombre x)
        {
            InitializeComponent();
            usuario = x.nombreUsuario;
            codigousuario = x.idusuario;
        }

        private void insertarEquipo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.ubicaciones' Puede moverla o quitarla según sea necesario.
            this.ubicacionesTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.ubicaciones);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.estados' Puede moverla o quitarla según sea necesario.
            this.estadosTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.estados);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.marcas' Puede moverla o quitarla según sea necesario.
            this.marcasTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.marcas);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.tipo_equipo' Puede moverla o quitarla según sea necesario.
            this.tipo_equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.tipo_equipo);
            // TODO: esta línea de código carga datos en la tabla 'bdInventarioHospitalLaPazDataSet.equipo' Puede moverla o quitarla según sea necesario.
            this.equipoTableAdapter.Fill(this.bdInventarioHospitalLaPazDataSet.equipo);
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
            txtUsuario.Text = usuario;
            txtFecha.Text = DateTime.Now.ToString("dd/MMMM/yyyy");
            cbxTipoEquipo.AutoCompleteMode = AutoCompleteMode.None;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fecha, descripcion, modelo, serie, activoFijo, observaciones, ipcpu, nombrecpu;
            int  tipo, marca, estado, ubicacionAnterior;
            
            ipcpu = "";
            nombrecpu = "";
            usuario = txtUsuario.Text;
            fecha = txtFecha.Text;
            descripcion = txtDescripcion.Text;
            modelo = txtmodelo.Text;
            serie = txtSerie.Text;
            activoFijo = txtActivoFijo.Text;
            observaciones = txtObservaciones.Text;
            tipo = Convert.ToInt32(cbxTipoEquipo.SelectedValue);
            marca = Convert.ToInt32(cbxMarcaEquipo.SelectedValue);
            estado = Convert.ToInt32(cbxEstado.SelectedValue);
            ubicacionAnterior = Convert.ToInt32(cbxUbicacionAnterior.SelectedValue);
            
            if(activoFijo.Contains("08") || activoFijo.Contains("09")|| activoFijo == "")
            {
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

                    if (this.equipoTableAdapter.insertarEquipo(codigousuario, fecha, tipo, marca, descripcion, modelo, serie, ipcpu, activoFijo, nombrecpu, estado, ubicacionAnterior, observaciones) == 1)
                    {
                        txtDescripcion.Clear();
                        txtmodelo.Clear();
                        txtSerie.Clear();
                        txtActivoFijo.Clear();
                        txtObservaciones.Clear();
                        txtIPCPU.Clear();
                        txtNombreCPU.Clear();
                        MessageBox.Show("Equipo registrado", "Confirmación de registro");
                    }
                    else
                        MessageBox.Show("Hubo un error con el registro", "Confirmación de registro");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Activo fijo no válido");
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

        private void cbxTipoEquipo_KeyUp(object sender, KeyEventArgs e)
        {
            string textoBuscar = cbxTipoEquipo.Text;
            var elementosFiltrados = this.tipo_equipoTableAdapter.nombreTipoEquipo(bdInventarioHospitalLaPazDataSet.tipo_equipo, "%" + textoBuscar + "%");
            cbxTipoEquipo.DataSource = elementosFiltrados;
            cbxTipoEquipo.DroppedDown = true;
            cbxTipoEquipo.SelectionStart = textoBuscar.Length;
            cbxTipoEquipo.SelectionLength = 0;
        }

        private void txtFecha_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(codigousuario.ToString());
        }

        private void equipoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.equipoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bdInventarioHospitalLaPazDataSet);

        }
    }
}
