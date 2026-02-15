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
    public class RenderizadorMenu: ToolStripProfessionalRenderer
    {
        private Color colorPrimario;
        private Color colorTexto;
        private int arrowThickness;

        public RenderizadorMenu (bool isMainMenu, Color colorPrimario, Color colorTexto):base (new menuControlTabla (isMainMenu, colorPrimario))
        {
            this.colorPrimario = colorPrimario;
            this.colorTexto = colorTexto;
            if (isMainMenu)
                arrowThickness = 3;
            else
                arrowThickness = 2;
        }
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            base.OnRenderItemText(e);
            e.Item.ForeColor = e.Item.Selected ? Color.White : colorTexto;
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            base.OnRenderArrow(e);
            var graph = e.Graphics;
            var arrowsize = new Size(5, 12);
            var arrowColor = e.Item.Selected ? Color.White: colorPrimario;
            var rect = new Rectangle(e.ArrowRectangle.Location.X, (e.ArrowRectangle.Height-arrowsize.Height)/2, arrowsize.Width, arrowsize.Height);
            using (GraphicsPath path = new GraphicsPath())
            using (Pen pen = new Pen(arrowColor, arrowThickness))
            {
                graph.SmoothingMode = SmoothingMode.AntiAlias;
                path.AddLine(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height / 2);
                path.AddLine(rect.Right, rect.Top + rect.Height / 2, rect.Left, rect.Top + rect.Height);
                graph.DrawPath(pen, path);
            }
        }
    }
}
