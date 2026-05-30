using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Timer = System.Windows.Forms.Timer;

namespace Flotante
{
    internal class Notificaciones
    {
        Label lbl;
        Timer timer;
        Timer fadeTimer;

        public Notificaciones(Label lbl)
        {
            this.lbl = lbl;

            fadeTimer = new Timer();
            fadeTimer.Interval = 200;
            fadeTimer.Tick += (s, e) =>
            {
                if (lbl.ForeColor.B < 250)
                {
                    int step = 15;
                    int r = Math.Min(192, lbl.ForeColor.R + step);
                    int g = Math.Min(192, lbl.ForeColor.G + step);
                    int b = Math.Min(255, lbl.ForeColor.B + step);
                    lbl.ForeColor = Color.FromArgb(r, g, b);
                }
                else
                {
                    fadeTimer.Stop();
                    lbl.Visible = false;
                    lbl.ForeColor = Color.Black;
                }
            };

            timer = new Timer();
            timer.Interval = 2000;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                fadeTimer.Start();
            };

            
        }

        public void Notificacion(string text)
        {
            lbl.Text = text;
            lbl.Visible = true;
            lbl.ForeColor = Color.FromArgb(255, lbl.ForeColor);
            timer.Stop();
            fadeTimer.Stop();
            lbl.ForeColor = Color.Black;
            timer.Start();
        }
    }


}
