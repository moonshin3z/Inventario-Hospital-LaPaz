using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.ComponentModel;


namespace Inventario_Hospital_La_Paz.Controles
{
    public class menuDesplegable: ContextMenuStrip
    {
        private bool isMainMenu;
        private int menuItemAltura = 25;
        private Color menuItemColorTexto = Color.Black;
        private Color colorPrimario = Color.FromArgb(65, 188, 193);
        private Bitmap menuItemTamañoEncabezado;

        public  menuDesplegable(IContainer container): base(container)
        {

        }

        
        public bool IsMainMenu { get => isMainMenu; set => isMainMenu = value; }
        public int MenuItemAltura { get => menuItemAltura; set => menuItemAltura = value; }
        public Color MenuItemColorTexto { get => menuItemColorTexto; set => menuItemColorTexto = value; }
        public Color ColorPrimario { get => colorPrimario; set => colorPrimario = value; }

        private void LoadMenuItemAppearance()
        {
            if(isMainMenu)
            {
                menuItemTamañoEncabezado = new Bitmap(25, 45);
                menuItemColorTexto = Color.Black;
                
            }
            else
            {
                menuItemTamañoEncabezado = new Bitmap(15, menuItemAltura); 
            }

            foreach(ToolStripMenuItem menuItemL1 in this.Items)
            {
                menuItemL1.ForeColor = menuItemColorTexto;
                menuItemL1.Font = new Font("Microsoft Yahei", 10);
                menuItemL1.ImageScaling = ToolStripItemImageScaling.None;
                if (menuItemL1.Image == null)
                    menuItemL1.Image = menuItemTamañoEncabezado;

                foreach (ToolStripMenuItem menuItemL2 in menuItemL1.DropDownItems)
                {
                    menuItemL2.ForeColor = menuItemColorTexto;
                    menuItemL2.Font = new Font("Microsoft Yahei", 10);
                    menuItemL2.ImageScaling = ToolStripItemImageScaling.None;
                    if (menuItemL2.Image == null)
                        menuItemL2.Image = menuItemTamañoEncabezado;
                }
            }
            
           
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if(this.DesignMode == false)
            {
                LoadMenuItemAppearance();
                this.Renderer = new RenderizadorMenu(IsMainMenu, colorPrimario, menuItemColorTexto);
            }
        }

       
    }
}
