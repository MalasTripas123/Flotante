using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flotante.Modelo
{
    class BotonesIconos : DataGridViewButtonCell
    {
        private readonly Image _icon;

        public BotonesIconos(Image icon) => _icon = icon;
        public BotonesIconos() : this(null) { }

        public override object Clone()
        {
            var clone = (BotonesIconos)base.Clone();
            // Copiar el icono a la celda clonada
            typeof(BotonesIconos)
                .GetField("_icon", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(clone, _icon);
            return clone;
        }

        protected override void Paint(Graphics g, Rectangle clip, Rectangle cellBounds,
            int rowIndex, DataGridViewElementStates state, object value, object formattedValue,
            string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle borderStyle,
            DataGridViewPaintParts paintParts)
        {
            base.Paint(g, clip, cellBounds, rowIndex, state, value, formattedValue,
                errorText, cellStyle, borderStyle, paintParts);

            if (_icon != null)
            {
                int x = cellBounds.X + (cellBounds.Width - _icon.Width) / 2;
                int y = cellBounds.Y + (cellBounds.Height - _icon.Height) / 2;
                g.DrawImage(_icon, x, y, _icon.Width, _icon.Height);
            }
        }
    }
}
