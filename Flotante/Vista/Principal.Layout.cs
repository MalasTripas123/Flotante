using Flotante.Vista;

namespace Flotante
{
    public partial class Principal
    {
        private const int WM_NCHITTEST = 0x0084;
        private const int HTLEFT = 10;
        private const int HTRIGHT = 11;
        private const int BORDE_REDIMENSION_HORIZONTAL = 8;
        private const int MARGEN_LAYOUT = 12;

        private bool ajustandoLayoutPrincipal;
        private int ultimoAnchoGuardado;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg != WM_NCHITTEST || !PuedeRedimensionarHorizontalmente())
            {
                return;
            }

            Point cursor = PointToClient(Cursor.Position);
            if (Configuraciones.posicion == 0 && cursor.X <= BORDE_REDIMENSION_HORIZONTAL)
            {
                m.Result = (IntPtr)HTLEFT;
            }
            else if (Configuraciones.posicion == 1 && cursor.X >= ClientSize.Width - BORDE_REDIMENSION_HORIZONTAL)
            {
                m.Result = (IntPtr)HTRIGHT;
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            if (!EstaDesplegadaPorTamano())
            {
                return;
            }

            WMAX = Math.Clamp(Width, 320, ObtenerAreaTrabajoPrincipal().Width);
            AplicarLayoutPrincipal();
        }

        protected override void OnResizeEnd(EventArgs e)
        {
            base.OnResizeEnd(e);
            GuardarAnchoDesplegadoActual();
        }

        private bool PuedeRedimensionarHorizontalmente()
        {
            return Visible &&
                WindowState == FormWindowState.Normal &&
                EstaDesplegadaPorTamano();
        }

        private bool EstaDesplegadaPorTamano()
        {
            return Width > WMIN + 20 && Height > HMIN + 20;
        }

        private void CargarMedidasDesdeConfiguracion()
        {
            Configuraciones.AplicarConfiguracionGlobal();
            WMAX = Configuraciones.WMAX;
            HMAX = Configuraciones.HMAX;
            WMIN = Configuraciones.WMIN;
            HMIN = Configuraciones.HMIN;
            ultimoAnchoGuardado = WMAX;
        }

        private void ActualizarAltoDesplegado()
        {
            HMAX = ObtenerAreaTrabajoPrincipal().Height;
            Configuraciones.HMAX = HMAX;
        }

        private Rectangle ObtenerAreaTrabajoPrincipal()
        {
            return Screen.FromControl(this).WorkingArea;
        }

        private void UbicarVentanaDesplegada()
        {
            Rectangle areaTrabajo = ObtenerAreaTrabajoPrincipal();
            switch (Configuraciones.posicion)
            {
                case 0:
                    Location = new Point(areaTrabajo.Right - Width, areaTrabajo.Top);
                    break;
                case 1:
                    Location = new Point(areaTrabajo.Left, areaTrabajo.Top);
                    break;
            }
        }

        private void GuardarAnchoDesplegadoActual()
        {
            if (!EstaDesplegadaPorTamano() || Width == ultimoAnchoGuardado)
            {
                return;
            }

            Configuraciones.GuardarAnchoDesplegado(Width);
            ultimoAnchoGuardado = Configuraciones.WMAX;
            WMAX = Configuraciones.WMAX;
        }

        private void AplicarLayoutPrincipal()
        {
            if (ajustandoLayoutPrincipal ||
                Width <= WMIN + 20 ||
                Height <= HMIN + 20 ||
                gb_botones == null ||
                flp_mural == null ||
                dgv_copiables == null ||
                gb_anadir == null)
            {
                return;
            }

            ajustandoLayoutPrincipal = true;
            try
            {
                int anchoContenido = Math.Max(260, ClientSize.Width - (MARGEN_LAYOUT * 2));
                int derechaContenido = MARGEN_LAYOUT + anchoContenido;
                int mitad = ClientSize.Height / 2;

                gb_botones.Left = MARGEN_LAYOUT;
                gb_botones.Width = anchoContenido;
                panel_notificacion.Width = Math.Max(120, gb_botones.Width - panel_notificacion.Left);

                cb_carpetas.Width = Math.Max(80, derechaContenido - cb_carpetas.Left - 58);
                btn_agregarCarpetas.Left = derechaContenido - 52;
                btn_carpetas.Left = derechaContenido - 23;

                flp_mural.Left = MARGEN_LAYOUT;
                flp_mural.Width = anchoContenido;
                int altoBotonPantallazo = btn_pantallazo?.Height ?? 23;
                flp_mural.Height = Math.Max(120, mitad - flp_mural.Top - altoBotonPantallazo - 14);

                if (btn_pantallazo != null)
                {
                    btn_pantallazo.Left = flp_mural.Left;
                    btn_pantallazo.Top = flp_mural.Bottom + 6;
                }

                int filaFiltroY = mitad + 8;
                label3.Top = filaFiltroY + 3;
                cb_filtrarCategoria.Top = filaFiltroY;
                btn_recargar.Top = filaFiltroY - 1;
                btn_recargar.Left = derechaContenido - btn_recargar.Width;
                cb_filtrarCategoria.Width = Math.Max(80, btn_recargar.Left - cb_filtrarCategoria.Left - 6);

                int topGrilla = cb_filtrarCategoria.Bottom + 6;
                if (btn_seleccionarCategorias != null)
                {
                    btn_seleccionarCategorias.Location = new Point(cb_filtrarCategoria.Left, cb_filtrarCategoria.Bottom + 5);
                    btn_seleccionarCategorias.Width = Math.Max(160, cb_filtrarCategoria.Width);
                    if (btn_seleccionarCategorias.Visible)
                    {
                        topGrilla = btn_seleccionarCategorias.Bottom + 6;
                    }
                }

                btn_cerrar.Left = MARGEN_LAYOUT;
                btn_cerrar.Top = ClientSize.Height - btn_cerrar.Height - MARGEN_LAYOUT;

                gb_anadir.Left = MARGEN_LAYOUT;
                gb_anadir.Width = anchoContenido;
                gb_anadir.Top = btn_cerrar.Top - gb_anadir.Height - 6;
                AjustarGrupoAgregarCopiable();

                dgv_copiables.Left = MARGEN_LAYOUT;
                dgv_copiables.Width = anchoContenido;
                dgv_copiables.Top = topGrilla;

                if (btn_eliminarSeleccionados != null)
                {
                    btn_eliminarSeleccionados.Left = dgv_copiables.Left;
                    btn_eliminarSeleccionados.Top = gb_anadir.Top - 29;
                    dgv_copiables.Height = Math.Max(120, btn_eliminarSeleccionados.Top - dgv_copiables.Top - 6);
                }
                else
                {
                    dgv_copiables.Height = Math.Max(120, gb_anadir.Top - dgv_copiables.Top - 6);
                }
            }
            finally
            {
                ajustandoLayoutPrincipal = false;
            }
        }

        private void AjustarGrupoAgregarCopiable()
        {
            int derechaGrupo = gb_anadir.Width - 6;

            btn_gestionarCategorias.Left = derechaGrupo - btn_gestionarCategorias.Width;
            int anchoCampos = Math.Max(80, btn_gestionarCategorias.Left - cb_categoria.Left - 6);

            txt_nombre.Width = Math.Max(80, derechaGrupo - txt_nombre.Left);
            txt_contenido.Width = Math.Max(80, derechaGrupo - txt_contenido.Left);
            cb_categoria.Width = anchoCampos;
        }
    }
}
