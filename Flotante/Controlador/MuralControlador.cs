using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Flotante.Controlador
{
    internal class MuralControlador
    {
        public static readonly string carpetaRaiz = @"C:\Mural";
        public static readonly string carpetaMinima = @"C:\Mural\Mural 1";

        private const int TamanoMiniatura = 75;

        private readonly Notificaciones notificaciones;

        public MuralControlador(Label lbl_notificaciones)
        {
            notificaciones = new Notificaciones(lbl_notificaciones);
        }

        public void AgregarBotonPegar(string carpeta, FlowLayoutPanel mural)
        {
            PictureBox pb = new PictureBox
            {
                Width = TamanoMiniatura,
                Height = TamanoMiniatura,
                SizeMode = PictureBoxSizeMode.CenterImage,
                Image = new Bitmap(Properties.Resources.paste_50),
                Tag = "boton_pegar",
                Cursor = Cursors.Hand,
                BackColor = Color.White
            };

            pb.Click += (s, e) =>
            {
                if (!Clipboard.ContainsImage())
                {
                    notificaciones.Notificacion("No hay imagen en el portapapeles");
                    return;
                }

                using Image? img = Clipboard.GetImage();
                if (img == null)
                {
                    return;
                }

                GuardarImagenEnCarpeta(img, carpeta, "imagen");
                CargarImagenesDeCarpeta(carpeta, mural);
                notificaciones.Notificacion("Imagen pegada en el mural");
            };

            mural.Controls.Add(pb);
        }

        public string GuardarImagenEnCarpeta(Image img, string carpeta, string prefijo)
        {
            Directory.CreateDirectory(carpeta);

            string nombreArchivo = $"{prefijo}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
            string rutaCompleta = Path.Combine(carpeta, nombreArchivo);
            img.Save(rutaCompleta, ImageFormat.Png);

            return rutaCompleta;
        }

        public void VerificarOCrearCarpetaRaiz()
        {
            if (!Directory.Exists(carpetaRaiz)) Directory.CreateDirectory(carpetaRaiz);
            if (!Directory.GetDirectories(carpetaRaiz).Any()) Directory.CreateDirectory(carpetaMinima);
        }

        public void Enter(DragEventArgs e)
        {
            IDataObject? data = e.Data;
            if (data != null &&
                (data.GetDataPresent(DataFormats.FileDrop) ||
                 data.GetDataPresent(DataFormats.Bitmap) ||
                 data.GetDataPresent(DataFormats.Text) ||
                 data.GetDataPresent(DataFormats.UnicodeText)))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        public async void Drop(DragEventArgs e, FlowLayoutPanel mural, string carpetaDestino, FileSystemWatcher watcher, FileSystemEventHandler createdEvent)
        {
            VerificarOCrearCarpetaRaiz();

            IDataObject? data = e.Data;
            if (data == null)
            {
                return;
            }

            bool imagenAgregada = false;

            try
            {
                if (data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[]? files = data.GetData(DataFormats.FileDrop) as string[];
                    if (files == null)
                    {
                        return;
                    }

                    foreach (string file in files)
                    {
                        if (!File.Exists(file))
                        {
                            continue;
                        }

                        string archivoDestino = Path.Combine(carpetaDestino, Path.GetFileName(file));
                        if (!string.Equals(Path.GetFullPath(file), Path.GetFullPath(archivoDestino), StringComparison.OrdinalIgnoreCase))
                        {
                            File.Copy(file, archivoDestino, true);
                            imagenAgregada = true;
                        }
                    }
                }
                else if (data.GetDataPresent(DataFormats.Bitmap) && data.GetData(DataFormats.Bitmap) is Image img)
                {
                    using Bitmap copia = new Bitmap(img);
                    GuardarImagenEnCarpeta(copia, carpetaDestino, "img");
                    imagenAgregada = true;
                }
                else if (data.GetDataPresent(DataFormats.Text))
                {
                    string? texto = data.GetData(DataFormats.Text) as string;
                    if (texto != null && Uri.TryCreate(texto, UriKind.Absolute, out Uri? url))
                    {
                        using HttpClient http = new HttpClient();
                        using Stream stream = await http.GetStreamAsync(url);
                        using Image imagenDescargada = Image.FromStream(stream);

                        GuardarImagenEnCarpeta(imagenDescargada, carpetaDestino, "img");
                        imagenAgregada = true;
                    }
                }

                if (imagenAgregada)
                {
                    CargarImagenesDeCarpeta(carpetaDestino, mural);
                    notificaciones.Notificacion("Imagen agregada");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar imagen: " + ex.Message);
            }
        }

        public void AgregarMiniatura(FlowLayoutPanel mural, string rutaArchivo)
        {
            Panel contenedor = new Panel
            {
                Width = TamanoMiniatura,
                Height = TamanoMiniatura,
                Margin = new Padding(5),
                BackColor = Color.Transparent,
                Tag = rutaArchivo
            };

            PictureBox pb = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = CrearMiniatura(rutaArchivo),
                Tag = rutaArchivo,
                Cursor = Cursors.Hand
            };

            pb.Click += (s, e) =>
            {
                try
                {
                    using Image original = Image.FromFile(rutaArchivo);
                    using Bitmap copiaPortapapeles = new Bitmap(original);
                    Clipboard.SetImage(copiaPortapapeles);
                    notificaciones.Notificacion("Imagen copiada al portapapeles");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al copiar imagen: " + ex.Message);
                }
            };

            Button btnCerrar = new Button
            {
                Text = "X",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 6, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Red,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(15, 15),
                Location = new Point(contenedor.Width - 15, 0)
            };
            btnCerrar.FlatAppearance.BorderSize = 0;

            btnCerrar.Click += (s, e) =>
            {
                try
                {
                    mural.Controls.Remove(contenedor);
                    LiberarControl(contenedor);

                    if (File.Exists(rutaArchivo))
                    {
                        File.Delete(rutaArchivo);
                    }

                    notificaciones.Notificacion("Imagen eliminada");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            };

            contenedor.Controls.Add(pb);
            contenedor.Controls.Add(btnCerrar);
            btnCerrar.BringToFront();

            mural.Controls.Add(contenedor);
        }

        public void CargarCarpetasEnCombo(ComboBox combo, string path, FlowLayoutPanel mural, EventHandler eh = null)
        {
            if (eh != null) combo.SelectedIndexChanged -= eh;
            VerificarOCrearCarpetaRaiz();

            if (Directory.Exists(carpetaRaiz))
            {
                combo.Items.Clear();
                foreach (var dir in Directory.EnumerateDirectories(carpetaRaiz, "*", SearchOption.AllDirectories)
                    .OrderBy(d => d, StringComparer.CurrentCultureIgnoreCase))
                {
                    combo.Items.Add(CrearItemCarpetaMural(dir, combo));
                }

                AjustarAnchoDesplegable(combo);

                if (combo.Items.Count > 0)
                {
                    try
                    {
                        string contenido = File.Exists(path) ? File.ReadAllText(path).Trim() : "";

                        if (!SeleccionarCarpetaPorRutaRelativa(combo, contenido) &&
                            !SeleccionarCarpetaPorNombreVisible(combo, contenido))
                        {
                            combo.SelectedIndex = 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            if (eh != null) combo.SelectedIndexChanged += eh;
        }

        public static string? ObtenerRutaCompletaSeleccionada(ComboBox combo)
        {
            return combo.SelectedItem switch
            {
                CarpetaMuralItem item => item.RutaCompleta,
                string texto when !string.IsNullOrWhiteSpace(texto) => Path.Combine(carpetaRaiz, NormalizarRutaRelativa(texto)),
                _ => null
            };
        }

        public static string? ObtenerRutaRelativaSeleccionada(ComboBox combo)
        {
            return combo.SelectedItem switch
            {
                CarpetaMuralItem item => item.RutaRelativa,
                string texto when !string.IsNullOrWhiteSpace(texto) => NormalizarRutaRelativa(texto),
                _ => null
            };
        }

        public static bool SeleccionarCarpetaPorRutaRelativa(ComboBox combo, string? rutaRelativa)
        {
            if (string.IsNullOrWhiteSpace(rutaRelativa))
            {
                return false;
            }

            string normalizada = NormalizarRutaRelativa(rutaRelativa);
            foreach (object item in combo.Items)
            {
                if (item is CarpetaMuralItem carpeta &&
                    string.Equals(carpeta.RutaRelativa, normalizada, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedItem = item;
                    return true;
                }
            }

            return false;
        }

        private static bool SeleccionarCarpetaPorNombreVisible(ComboBox combo, string? nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            foreach (object item in combo.Items)
            {
                if (string.Equals(item.ToString(), nombre, StringComparison.OrdinalIgnoreCase) ||
                    item is CarpetaMuralItem carpeta &&
                    string.Equals(Path.GetFileName(carpeta.RutaRelativa), nombre, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedItem = item;
                    return true;
                }
            }

            return false;
        }

        private static CarpetaMuralItem CrearItemCarpetaMural(string rutaCompleta, ComboBox combo)
        {
            string rutaRelativa = Path.GetRelativePath(carpetaRaiz, rutaCompleta);
            return new CarpetaMuralItem(
                rutaCompleta,
                NormalizarRutaRelativa(rutaRelativa),
                CrearNombreVisible(rutaRelativa, combo));
        }

        private static string CrearNombreVisible(string rutaRelativa, ComboBox combo)
        {
            string[] partes = NormalizarRutaRelativa(rutaRelativa)
                .Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length == 0)
            {
                return "";
            }

            string[] invertidas = partes.Reverse().ToArray();
            string nombreCompleto = string.Join("/", invertidas);
            int anchoDisponible = Math.Max(40, combo.Width - SystemInformation.VerticalScrollBarWidth - 8);

            if (TextRenderer.MeasureText(nombreCompleto, combo.Font).Width <= anchoDisponible ||
                invertidas.Length <= 2)
            {
                return nombreCompleto;
            }

            string abreviado = $"{invertidas[0]}/.../{invertidas[^1]}";
            if (TextRenderer.MeasureText(abreviado, combo.Font).Width <= anchoDisponible)
            {
                return abreviado;
            }

            return abreviado;
        }

        private static void AjustarAnchoDesplegable(ComboBox combo)
        {
            int maximo = combo.Width;
            foreach (object item in combo.Items)
            {
                int ancho = TextRenderer.MeasureText(item.ToString(), combo.Font).Width + 30;
                maximo = Math.Max(maximo, ancho);
            }

            combo.DropDownWidth = maximo;
        }

        private static string NormalizarRutaRelativa(string ruta)
        {
            return ruta
                .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar)
                .Trim(Path.DirectorySeparatorChar);
        }

        private sealed class CarpetaMuralItem
        {
            public CarpetaMuralItem(string rutaCompleta, string rutaRelativa, string nombreVisible)
            {
                RutaCompleta = rutaCompleta;
                RutaRelativa = rutaRelativa;
                NombreVisible = nombreVisible;
            }

            public string RutaCompleta { get; }
            public string RutaRelativa { get; }
            public string NombreVisible { get; }

            public override string ToString()
            {
                return NombreVisible;
            }
        }

        public void CargarImagenesDeCarpeta(string carpeta, FlowLayoutPanel mural)
        {
            VerificarOCrearCarpetaRaiz();

            mural.SuspendLayout();
            try
            {
                LimpiarMural(mural);

                if (!Directory.Exists(carpeta))
                {
                    return;
                }

                AgregarBotonPegar(carpeta, mural);

                foreach (string archivo in Directory.EnumerateFiles(carpeta, "*.*")
                    .Where(EsArchivoDeImagen)
                    .OrderBy(File.GetCreationTime))
                {
                    try
                    {
                        AgregarMiniatura(mural, archivo);
                    }
                    catch
                    {
                        // Ignorar archivos corruptos o formatos que GDI+ no pueda leer.
                    }
                }
            }
            finally
            {
                mural.ResumeLayout();
            }
        }

        public void LimpiarMural(FlowLayoutPanel mural)
        {
            while (mural.Controls.Count > 0)
            {
                Control control = mural.Controls[0];
                mural.Controls.RemoveAt(0);
                LiberarControl(control);
            }
        }

        private static bool EsArchivoDeImagen(string path)
        {
            return path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                   path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                   path.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                   path.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase);
        }

        private static Bitmap CrearMiniatura(string rutaArchivo)
        {
            using Image original = Image.FromFile(rutaArchivo);

            Bitmap miniatura = new Bitmap(TamanoMiniatura, TamanoMiniatura);
            using Graphics g = Graphics.FromImage(miniatura);
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle destino = CalcularRectanguloAjustado(original.Size, miniatura.Size);
            g.DrawImage(original, destino);

            return miniatura;
        }

        private static Rectangle CalcularRectanguloAjustado(Size origen, Size destino)
        {
            float proporcion = Math.Min(
                (float)destino.Width / origen.Width,
                (float)destino.Height / origen.Height);

            int ancho = Math.Max(1, (int)(origen.Width * proporcion));
            int alto = Math.Max(1, (int)(origen.Height * proporcion));
            int x = (destino.Width - ancho) / 2;
            int y = (destino.Height - alto) / 2;

            return new Rectangle(x, y, ancho, alto);
        }

        private static void LiberarControl(Control control)
        {
            foreach (Control child in control.Controls.Cast<Control>().ToList())
            {
                LiberarControl(child);
            }

            if (control is PictureBox pb)
            {
                pb.Image?.Dispose();
                pb.Image = null;
            }

            control.Dispose();
        }
    }
}
