using Flotante.Controlador;
using Flotante.Modelo;
using Flotante.Vista;

namespace Flotante
{
    public partial class Principal
    {
        private Button? btn_pantallazo;
        private Button? btn_eliminarSeleccionados;
        private Button? btn_seleccionarCategorias;
        private bool capturandoPantallazo;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ConfigurarCategoriaPorFiltro();
            ConfigurarBotonPantallazo();
            ConfigurarBotonSeleccionarCategorias();
            ConfigurarBotonEliminarSeleccionados();
            ConfigurarIconoBandeja();
        }

        private void ConfigurarCategoriaPorFiltro()
        {
            cb_filtrarCategoria.SelectedIndexChanged += (s, e) =>
            {
                SeleccionarCategoriaDelFiltroEnFormulario();
                ActualizarBotonSeleccionarCategorias();
            };
            cb_categoria.DataSourceChanged += (s, e) => SeleccionarCategoriaDelFiltroEnFormulario();
            btn_cancelar.Click += (s, e) => SeleccionarCategoriaDelFiltroEnFormulario();
            btn_agregarEditar.Click += (s, e) => SeleccionarCategoriaDelFiltroEnFormulario();

            SeleccionarCategoriaDelFiltroEnFormulario();
        }

        private void SeleccionarCategoriaDelFiltroEnFormulario()
        {
            if (selectedId != -1 ||
                cb_categoria.DataSource == null)
            {
                return;
            }

            if (cb_filtrarCategoria.SelectedIndex <= 0 ||
                cb_filtrarCategoria.SelectedValue == null ||
                EsFiltroVariasCategoriasSeleccionado())
            {
                cb_categoria.SelectedIndex = 0;
                return;
            }

            cb_categoria.SelectedValue = cb_filtrarCategoria.SelectedValue;
        }

        private void ConfigurarBotonPantallazo()
        {
            if (btn_pantallazo != null)
            {
                return;
            }

            btn_pantallazo = new Button
            {
                Name = "btn_pantallazo",
                Text = "Pantallazo",
                Location = new Point(flp_mural.Left, flp_mural.Bottom + 6),
                Size = new Size(96, 23),
                UseVisualStyleBackColor = true
            };
            btn_pantallazo.Click += btn_pantallazo_Click;

            Controls.Add(btn_pantallazo);
            btn_pantallazo.BringToFront();

            AjustarLayoutPantallazo();
        }

        private void ConfigurarBotonSeleccionarCategorias()
        {
            if (btn_seleccionarCategorias != null)
            {
                return;
            }

            btn_seleccionarCategorias = new Button
            {
                Name = "btn_seleccionarCategorias",
                Text = "Seleccionar categor\u00EDas",
                Location = new Point(cb_filtrarCategoria.Left, cb_filtrarCategoria.Bottom + 5),
                Size = new Size(160, 23),
                UseVisualStyleBackColor = true,
                Visible = false
            };
            btn_seleccionarCategorias.Click += btn_seleccionarCategorias_Click;

            Controls.Add(btn_seleccionarCategorias);
            btn_seleccionarCategorias.BringToFront();

            ActualizarBotonSeleccionarCategorias();
        }

        private void ConfigurarBotonEliminarSeleccionados()
        {
            if (btn_eliminarSeleccionados != null)
            {
                return;
            }

            btn_eliminarSeleccionados = new Button
            {
                Name = "btn_eliminarSeleccionados",
                Text = "Eliminar seleccionados",
                Location = new Point(dgv_copiables.Left, gb_anadir.Top - 29),
                Size = new Size(154, 23),
                UseVisualStyleBackColor = true
            };
            btn_eliminarSeleccionados.Click += btn_eliminarSeleccionados_Click;

            Controls.Add(btn_eliminarSeleccionados);
            btn_eliminarSeleccionados.BringToFront();

            AjustarLayoutPantallazo();
        }

        private void AjustarLayoutPantallazo()
        {
            AplicarLayoutPrincipal();
        }

        private void btn_eliminarSeleccionados_Click(object? sender, EventArgs e)
        {
            controlesCopiables.EliminarCopiablesSeleccionados();
        }

        private void btn_seleccionarCategorias_Click(object? sender, EventArgs e)
        {
            using SeleccionarCategoriasFiltro dialogo = new SeleccionarCategoriasFiltro(
                BaseDeDatosCopiables.stringConexion,
                controlesCopiables.ObtenerCategoriasFiltroMultiple());

            if (MostrarDialogoModalSinDisponer(dialogo) == DialogResult.OK)
            {
                controlesCopiables.EstablecerCategoriasFiltroMultiple(dialogo.CategoriasSeleccionadas);
                controlesCopiables.CargarCopiables();
                ActualizarBotonSeleccionarCategorias();
            }
        }

        private void ActualizarBotonSeleccionarCategorias()
        {
            if (btn_seleccionarCategorias == null || controlesCopiables == null)
            {
                return;
            }

            bool visible = EsFiltroVariasCategoriasSeleccionado();
            btn_seleccionarCategorias.Visible = visible;

            int seleccionadas = controlesCopiables.ObtenerCategoriasFiltroMultiple().Count;
            btn_seleccionarCategorias.Text = seleccionadas > 0
                ? $"Seleccionar categor\u00EDas ({seleccionadas})"
                : "Seleccionar categor\u00EDas";

            AjustarLayoutPantallazo();
        }

        private bool EsFiltroVariasCategoriasSeleccionado()
        {
            return cb_filtrarCategoria.SelectedValue != null &&
                int.TryParse(cb_filtrarCategoria.SelectedValue.ToString(), out int id) &&
                id == CopiablesControlador.ValorFiltroVariasCategorias;
        }

        private async void btn_pantallazo_Click(object? sender, EventArgs e)
        {
            if (capturandoPantallazo)
            {
                return;
            }

            string? carpetaSeleccionada = ObtenerCarpetaMuralSeleccionada();
            if (carpetaSeleccionada == null)
            {
                MessageBox.Show("Seleccione un mural antes de tomar un pantallazo.");
                return;
            }

            capturandoPantallazo = true;
            btn_pantallazo!.Enabled = false;

            bool timerActivo = _timer?.Enabled ?? false;
            double opacidadAnterior = Opacity;
            bool topMostAnterior = TopMost;

            try
            {
                _timer?.Stop();
                TopMost = false;
                Opacity = 0;
                Hide();
                Application.DoEvents();

                await Task.Delay(350);
                Application.DoEvents();

                using Bitmap pantallazo = CapturarPantallaCompleta();

                Opacity = opacidadAnterior;
                Show();
                RestaurarVentanaDesplegada();

                controlesMural.GuardarImagenEnCarpeta(pantallazo, carpetaSeleccionada, "pantallazo");
                controlesMural.CargarImagenesDeCarpeta(carpetaSeleccionada, flp_mural);

                new Notificaciones(lbl_notificacion).Notificacion("Pantallazo agregado al mural");
            }
            catch (Exception ex)
            {
                Opacity = opacidadAnterior;
                Show();
                RestaurarVentanaDesplegada();
                MessageBox.Show("Error al tomar pantallazo: " + ex.Message);
            }
            finally
            {
                if (timerActivo)
                {
                    _timer?.Start();
                }

                TopMost = topMostAnterior;
                btn_pantallazo.Enabled = true;
                capturandoPantallazo = false;
            }
        }

        private string? ObtenerCarpetaMuralSeleccionada()
        {
            return MuralControlador.ObtenerRutaCompletaSeleccionada(cb_carpetas);
        }

        private static Bitmap CapturarPantallaCompleta()
        {
            Rectangle bounds = SystemInformation.VirtualScreen;
            Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height);

            using Graphics g = Graphics.FromImage(bitmap);
            g.CopyFromScreen(bounds.Left, bounds.Top, 0, 0, bounds.Size);

            return bitmap;
        }

        private void RestaurarVentanaDesplegada()
        {
            ActualizarAltoDesplegado();
            pb_icon.Visible = false;
            Size = new Size(WMAX, HMAX);
            AplicarLayoutPrincipal();

            UbicarVentanaDesplegada();

            maximized = true;
            ForzarSiempreAlFrente();
        }
    }
}
