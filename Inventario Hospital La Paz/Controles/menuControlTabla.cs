using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Inventario_Hospital_La_Paz.Controles
{
    public class menuControlTabla: ProfessionalColorTable
    {
        private Color colorFondo;
        private Color colorBarraLateral;
        private Color colorBorde;
        private Color colorItemMenuBorde;
        private Color menuItemSeleccionado;

        public menuControlTabla(bool isMainMenu, Color colorPrimario)
        {
            if(isMainMenu)
            {
                colorFondo = Color.FromArgb(33, 156, 187);
                colorBarraLateral = Color.FromArgb(8, 145, 200);
                colorBorde = Color.FromArgb(16, 51, 115);
                colorItemMenuBorde = colorPrimario;
                menuItemSeleccionado = colorPrimario;
            }
            else
            {
                colorFondo = Color.White;
                colorBarraLateral = Color.FromArgb(8,145, 200);
                colorBorde = Color.LightCyan;
                colorItemMenuBorde = colorPrimario;
                menuItemSeleccionado = colorPrimario;
            }
        }

        public override Color ToolStripDropDownBackground
        {
            get
            {
                return colorFondo;
            }
        }
        public override Color MenuBorder
        {
            get
            {
                return colorBorde;
            }
        }
        public override Color MenuItemBorder
        {
            get
            {
                return colorItemMenuBorde;
            }
        }
        public override Color MenuItemSelected
        {
            get
            {
                return menuItemSeleccionado;
            }
        }
        public override Color ImageMarginGradientBegin 
        {
            get
            {
                return Color.White;
            }
        }
        public override Color ImageMarginGradientMiddle 
        {
            get
            {
                return Color.White;
            }
        }
        public override Color ImageMarginRevealedGradientEnd 
        {
            get
            {
                return Color.White;
            }
        }
       
    }
}
