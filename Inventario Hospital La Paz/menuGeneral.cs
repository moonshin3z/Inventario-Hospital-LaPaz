using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventario_Hospital_La_Paz
{

    public partial class menuGeneral : Form
    {
        private Image originalImage;
        private Bitmap illuminatedImage;
        string nombreUsuario;
        int idusuario;
        public menuGeneral(pasarNombre x)
        {
            InitializeComponent();
            lblHora.Text = "";
            nombreUsuario = x.nombreUsuario.ToString();
            idusuario = x.idusuario;
            timer1.Start();
            lblHora.BackColor = Color.FromArgb(33, 156, 187);
            originalImage = pictureBox2.Image;
            lblFecha.Text = DateTime.Now.ToString("D");

        }

        private void menuGeneral_Load(object sender, EventArgs e)
        {
                       
            BackColor = Color.White;
            imagenEquipo.BackColor = Color.FromArgb(33, 156, 187);
            imagenMarcas.BackColor = Color.FromArgb(33, 156, 187);
            imagenTipoEquipo.BackColor = Color.FromArgb(33, 156, 187);
            imagenEstados.BackColor = Color.FromArgb(33, 156, 187);
            imagenUbicaciones.BackColor = Color.FromArgb(33, 156, 187);
            label1.BackColor = Color.FromArgb(33, 156, 187);
            label3.BackColor = Color.FromArgb(33, 156, 187);

            labelBienvenida.Text = "Bienvenido/a: " + nombreUsuario;
            lblEquipo.BackColor = Color.FromArgb(37, 150, 190);
            lblMarcas.BackColor = Color.FromArgb(37, 150, 190);
            lblTipoEquipo.BackColor = Color.FromArgb(37, 150, 190);
            lblEstados.BackColor = Color.FromArgb(37, 150, 190);
            lblUbicaciones.BackColor = Color.FromArgb(37, 150, 190);


        }

        private void labelBienvenida_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void pictureBox9_MouseEnter(object sender, EventArgs e)
        {
        }

        private void pictureBox9_MouseLeave(object sender, EventArgs e)
        {
        }

        private void pictureBox6_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void pictureBox6_MouseLeave(object sender, EventArgs e)
        {
        }

        private void pictureBox10_MouseEnter(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void menúPrincipalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
      
        }

        private void asdfasdToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
         
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label2_MouseEnter(object sender, EventArgs e)
        {
            //35, 62, 122
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
        }

        private void menuDesplegable1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void button6_MouseEnter(object sender, EventArgs e)
        {
        }

        private void button6_MouseLeave(object sender, EventArgs e)
        {
           
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            menuDesplegableEquipos.Show(lblEquipo, lblEquipo.Width, 0);
        }

        private void lblEquipo_MouseEnter(object sender, EventArgs e)
        {
            lblEquipo.BackColor = Color.FromArgb(246, 179, 49);
            imagenEquipo.BackColor = Color.FromArgb(246, 179, 49);
        }

        private void lblEquipo_MouseLeave(object sender, EventArgs e)
        {
            lblEquipo.BackColor = Color.FromArgb(37, 150, 190);
            imagenEquipo.BackColor = Color.FromArgb(37, 150, 190);

        }

        private void imagenEquipo_Click(object sender, EventArgs e)
        {
            menuDesplegableEquipos.Show(lblEquipo, lblEquipo.Width, 0);

        }

        private void menuDesplegable1_Opening_1(object sender, CancelEventArgs e)
        {

        }

        private void insertarToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void insertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pasarNombre enviado;
            enviado.nombreUsuario = nombreUsuario;
            enviado.idusuario = idusuario;
            insertarEquipo insertarEquipo = new insertarEquipo(enviado);
            MostrarFormulario(insertarEquipo);
            labelBienvenida.Hide();
            lblFecha.Hide();
        }

        private void arToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pasarNombre enviado;
            enviado.nombreUsuario = nombreUsuario;
            enviado.idusuario = idusuario;
            modificarEquipo modificarEquipo = new modificarEquipo(enviado, this);
            MostrarFormulario(modificarEquipo);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void eliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pasarNombre enviado;
            enviado.nombreUsuario = nombreUsuario;
            enviado.idusuario = idusuario;
            eliminarEquipo eliminarEquipo = new eliminarEquipo(enviado, this);
            MostrarFormulario(eliminarEquipo);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            consultaEquipo consultaEquipo = new consultaEquipo();
            MostrarFormulario(consultaEquipo);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void lblEsconder_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_2(object sender, EventArgs e)
        {
            menuDesplegableMarcas.Show(lblMarcas, lblMarcas.Width, 0);
        }

        private void insertarToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            insertarMarcas insertarMarcas = new insertarMarcas();
            MostrarFormulario(insertarMarcas);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            eliminarMarca eliminarMarca = new eliminarMarca(this);
            MostrarFormulario(eliminarMarca);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            modificarMarca modificarMarca = new modificarMarca(this);
            MostrarFormulario(modificarMarca);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void consultaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            consultaMarca consultaMarca = new consultaMarca();
            MostrarFormulario(consultaMarca);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void lblMarcas_MouseEnter(object sender, EventArgs e)
        {
            lblMarcas.BackColor = Color.FromArgb(246, 179, 49);
            imagenMarcas.BackColor = Color.FromArgb(246, 179, 49);
        }

        private void lblMarcas_MouseLeave(object sender, EventArgs e)
        {
            lblMarcas.BackColor = Color.FromArgb(37, 150, 190);
            imagenMarcas.BackColor = Color.FromArgb(37, 150, 190);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void MostrarFormulario (Form formHijo)
        {
            panel1.Controls.Clear();
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;
            panel1.Controls.Add(formHijo);
           
           
            panel1.Tag = formHijo;
            formHijo.Show();
        }

        private void label2_MouseEnter_1(object sender, EventArgs e)
        {
            lblTipoEquipo.BackColor = Color.FromArgb(246, 179, 49);
            imagenTipoEquipo.BackColor = Color.FromArgb(246, 179, 49);
        }

        private void lblTipoEquipo_MouseLeave(object sender, EventArgs e)
        {
            lblTipoEquipo.BackColor = Color.FromArgb(37, 150, 190);
            imagenTipoEquipo.BackColor = Color.FromArgb(37, 150, 190);
        }

        private void lblTipoEquipo_Click(object sender, EventArgs e)
        {
            menuDesplegableTipoEquipo.Show(lblTipoEquipo, lblTipoEquipo.Width, 0);
        }

        private void inssertarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            insertarTipoEquipo insertarTipoEquipo = new insertarTipoEquipo();
            MostrarFormulario(insertarTipoEquipo);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void modificarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            modificarTipoEquipo modificarTipoEquipo = new modificarTipoEquipo(this);
            MostrarFormulario(modificarTipoEquipo);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void eliminarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            eliminarTipoEquipo eliminarTipoEquipo = new eliminarTipoEquipo(this);
            MostrarFormulario(eliminarTipoEquipo);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void consultaToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            consultaTipoEquipo consultaTipoEquipo = new consultaTipoEquipo();
            MostrarFormulario(consultaTipoEquipo);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void insertarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            insertarEstado insertarEstado = new insertarEstado();
            MostrarFormulario (insertarEstado);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void modificarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            modificarEstado modificarEstado = new modificarEstado(this);
            MostrarFormulario(modificarEstado);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void eliminarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            eliminarEstado eliminarEstado = new eliminarEstado(this);
            MostrarFormulario(eliminarEstado);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void consultaToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            consultaEstados consultaEstados = new consultaEstados();
            MostrarFormulario(consultaEstados);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void lblEstados_Click(object sender, EventArgs e)
        {
            menuDesplegableEstados.Show(lblEstados, lblEstados.Width, 0);
        }

        private void lblEstados_MouseEnter(object sender, EventArgs e)
        {
            lblEstados.BackColor = Color.FromArgb(246, 179, 49);
            imagenEstados.BackColor = Color.FromArgb(246, 179, 49);
        }

        private void lblEstados_MouseLeave(object sender, EventArgs e)
        {
            lblEstados.BackColor = Color.FromArgb(37, 150, 190);
            imagenEstados.BackColor = Color.FromArgb(37, 150, 190);
        }

        private void label2_Click_3(object sender, EventArgs e)
        {
            menuDesplegableUbicaciones.Show(lblUbicaciones, lblUbicaciones.Width, 0);
            
        }

        private void lblUbicaciones_MouseLeave(object sender, EventArgs e)
        {
            lblUbicaciones.BackColor = Color.FromArgb(37, 150, 190);
            imagenUbicaciones.BackColor = Color.FromArgb(37, 150, 190);
        }

        private void lblUbicaciones_MouseEnter(object sender, EventArgs e)
        {
            lblUbicaciones.BackColor = Color.FromArgb(246, 179, 49);
            imagenUbicaciones.BackColor = Color.FromArgb(246, 179, 49); 
        }

        private void insertarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            insertarUbicaciones insertarUbicaciones = new insertarUbicaciones();
            MostrarFormulario(insertarUbicaciones);
            labelBienvenida.Hide();
            lblFecha.Hide();

        }

        private void modificarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            modificarUbicaciones modificarUbicaciones = new modificarUbicaciones(this);
            MostrarFormulario(modificarUbicaciones);
            labelBienvenida.Hide();
            lblFecha.Hide();
        }

        private void eliminarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            eliminarUbicaciones eliminarUbicaciones = new eliminarUbicaciones(this);
            MostrarFormulario(eliminarUbicaciones);
            labelBienvenida.Hide();
            lblFecha.Hide();
        }

        private void consultaToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            consultaUbicaciones consultaUbicaciones = new consultaUbicaciones();
            MostrarFormulario (consultaUbicaciones);
            labelBienvenida.Hide() ;
            lblFecha.Hide();
        }

        private void reporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReporteEquipo reporteEquipo = new ReporteEquipo();
            MostrarFormulario(reporteEquipo);
            labelBienvenida.Hide() ;
            lblFecha.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            labelBienvenida.Show();
            lblFecha.Show();
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label2);



        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
           
        }

        private void lblHora_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

      
        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {

            pictureBox2.Image = originalImage;
            illuminatedImage?.Dispose(); // Liberar recursos de la imagen iluminada
            illuminatedImage = null;

        }


        private void pictureBox2_MouseMove(object sender, MouseEventArgs e)
        {
            if (illuminatedImage == null)
            {
                illuminatedImage = new Bitmap(originalImage);
            }

            using (Graphics g = Graphics.FromImage(illuminatedImage))
            {
                g.DrawImage(illuminatedImage, 0, 0);

                
                float radius = 50; 
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(e.X - radius, e.Y - radius, radius * 2, radius * 2);

                   
                    using (PathGradientBrush brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(120, Color.White); 
                        brush.SurroundColors = new Color[] { Color.Transparent }; 
                        
                        g.FillRectangle(brush, new Rectangle(0, 0, originalImage.Width, originalImage.Height));
                    }
                }
            }

            pictureBox2.Image = illuminatedImage;


        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
           
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void panel2_MouseLeave(object sender, EventArgs e)
        {
            

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void menuDesplegableEstados_Opening(object sender, CancelEventArgs e)
        {

        }

        private void menuDesplegableEquipos_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
 
   
