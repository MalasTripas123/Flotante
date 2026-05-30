namespace Flotante
{
    public partial class Principal
    {
        private NotifyIcon? iconoBandeja;
        private ContextMenuStrip? menuBandeja;
        private ToolStripMenuItem? itemMostrarOcultar;
        private ToolStripMenuItem? itemFijarDesfijar;
        private bool ventanaFijada;

        private void ConfigurarIconoBandeja()
        {
            if (iconoBandeja != null)
            {
                return;
            }

            ToolStripMenuItem itemCerrar = new ToolStripMenuItem("Cerrar");
            itemCerrar.Click += (s, e) => CerrarDesdeBandeja();

            itemMostrarOcultar = new ToolStripMenuItem();
            itemMostrarOcultar.Click += (s, e) => AlternarVisibilidadDesdeBandeja();

            itemFijarDesfijar = new ToolStripMenuItem();
            itemFijarDesfijar.Click += (s, e) => AlternarFijadoDesdeBandeja();

            menuBandeja = new ContextMenuStrip();
            menuBandeja.Items.AddRange(new ToolStripItem[]
            {
                itemCerrar,
                itemMostrarOcultar,
                itemFijarDesfijar
            });
            menuBandeja.Opening += (s, e) => ActualizarMenuBandeja();

            iconoBandeja = new NotifyIcon
            {
                Icon = Icon,
                Text = "Flotante",
                ContextMenuStrip = menuBandeja,
                Visible = true
            };

            VisibleChanged += (s, e) => ActualizarMenuBandeja();
            FormClosed += (s, e) => LiberarIconoBandeja();

            ActualizarMenuBandeja();
        }

        private void AlternarVisibilidadDesdeBandeja()
        {
            if (Visible)
            {
                Hide();
            }
            else
            {
                MostrarDesdeBandeja();
            }

            ActualizarMenuBandeja();
        }

        private void AlternarFijadoDesdeBandeja()
        {
            ventanaFijada = !ventanaFijada;

            if (ventanaFijada)
            {
                MostrarDesdeBandeja();
            }

            ActualizarMenuBandeja();
        }

        private void MostrarDesdeBandeja()
        {
            if (!Visible)
            {
                Show();
            }

            Opacity = 1;
            WindowState = FormWindowState.Normal;

            if (ventanaFijada)
            {
                RestaurarVentanaDesplegada();
            }
            else
            {
                ForzarSiempreAlFrente();
            }
        }

        private void CerrarDesdeBandeja()
        {
            if (iconoBandeja != null)
            {
                iconoBandeja.Visible = false;
            }

            Close();
        }

        private void ActualizarMenuBandeja()
        {
            if (itemMostrarOcultar != null)
            {
                itemMostrarOcultar.Text = Visible ? "Ocultar" : "Mostrar";
            }

            if (itemFijarDesfijar != null)
            {
                itemFijarDesfijar.Text = ventanaFijada ? "Desfijar" : "Fijar";
            }
        }

        private void LiberarIconoBandeja()
        {
            if (iconoBandeja != null)
            {
                iconoBandeja.Visible = false;
                iconoBandeja.Dispose();
                iconoBandeja = null;
            }

            menuBandeja?.Dispose();
            menuBandeja = null;
        }
    }
}
