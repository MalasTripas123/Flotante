using Flotante.Controlador;
using Flotante.Modelo;
using Flotante.Vista;
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ComboBox = System.Windows.Forms.ComboBox;
using Image = System.Drawing.Image;
using Timer = System.Windows.Forms.Timer;

namespace Flotante
{

    public partial class Principal : Form
    {
        private int WMAX = Configuraciones.WMAX;
        private int HMAX = Configuraciones.HMAX;
        private int WMIN = Configuraciones.WMIN;
        private int HMIN = Configuraciones.HMIN;
        private bool maximized = false;

        private int selectedId = -1;
        private string CB_CAT_PERMAPOSITION_PATH;
        public string CB_CARPETAS_PERMAPOSITION_PATH;
        private Timer _timer;

        Configuraciones configuraciones;
        MuralControlador controlesMural;
        CopiablesControlador controlesCopiables;
        BotonesIconosControlador botonesCopiables = new BotonesIconosControlador();

        private FileSystemWatcher watcher;

        public Principal()
        {

            InitializeComponent();
            lbl_notificacion.Select();

            configuraciones = new Configuraciones();
            BaseDeDatosCopiables bd = new BaseDeDatosCopiables(BaseDeDatosCopiables.dbFile);

            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(appData, "FlotanteApp");
            Directory.CreateDirectory(appFolder);
            CB_CAT_PERMAPOSITION_PATH = Path.Combine(appFolder, "CB_CAT_PERMAPOSITION.txt");
            CB_CARPETAS_PERMAPOSITION_PATH = Path.Combine(appFolder, "CB_CARPETAS_PERMAPOSITION.txt");

            if (!File.Exists(CB_CAT_PERMAPOSITION_PATH)) File.Create(CB_CAT_PERMAPOSITION_PATH).Close();
            if (!File.Exists(CB_CARPETAS_PERMAPOSITION_PATH)) File.Create(CB_CARPETAS_PERMAPOSITION_PATH).Close();

        }
        //
        //
        //
        // EVENTOS VENTANA
        //
        // LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            controlesCopiables = new CopiablesControlador(txt_nombre, txt_contenido, cb_categoria, dgv_copiables, BaseDeDatosCopiables.stringConexion, gb_anadir, btn_agregarEditar, btn_cancelar, cb_filtrarCategoria, lbl_notificacion);
            controlesMural = new MuralControlador(lbl_notificacion);
            ConfiguracionInicial();
            // CARGAR COMBOS
            controlesMural.CargarCarpetasEnCombo(cb_carpetas, CB_CARPETAS_PERMAPOSITION_PATH, flp_mural, cb_carpetas_SelectedIndexChanged);
            controlesCopiables.CargarComboCategoriasCopiables(cb_categoria, "Sin categoría");
            cb_filtrarCategoria.SelectedIndexChanged -= cb_filtrarCategoria_SelectedIndexChanged;
            controlesCopiables.CargarComboCategoriasCopiables(cb_filtrarCategoria, "Todas las categorías");
            controlesCopiables.SeleccionGuardadaFiltrarCategoriaCopiables(CB_CAT_PERMAPOSITION_PATH);
            cb_filtrarCategoria.SelectedIndexChanged += cb_filtrarCategoria_SelectedIndexChanged;
            // CONFIGURAR Y CARGAR DGV COPIABLES
            controlesCopiables.CargarCopiables();
            botonesCopiables.CrearBotones(dgv_copiables);
            controlesCopiables.PesosColumnasCopiables();
            // CARGAR MURAL
            controlesMural.CargarImagenesDeCarpeta(MuralControlador.ObtenerRutaCompletaSeleccionada(cb_carpetas) ?? "", flp_mural);
            // WATCHER
            IniciarWatcherCarpetasMurales();
            // TIMER
            ConfiguracionTimer();
        }
        //
        // AL CAMBIAR EL TAMAÑO DE LA VENTANA
        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            MostrarOcultarIcono();
            dgv_copiables.ClearSelection();
        }
        //
        // CLICK BOTÓN CERRAR
        private void btn_cerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //
        // AL CLICK EN EL BOTÓN RECARGAR
        private void txt_recargar_Click(object sender, EventArgs e)
        {
            controlesCopiables.CargarCopiables();
        }
        //
        //
        // EVENTOS COPIABLES
        //
        // CLICK BOTÓN AGREGAR / EDITAR COPIABLE
        private void btn_agregarEditar_Click(object sender, EventArgs e)
        {
            if (!controlesCopiables.ValidarDatosCopiable()) return;

            using (SQLiteConnection con = new SQLiteConnection(BaseDeDatosCopiables.stringConexion))
            {
                try
                {
                    con.Open();
                    if (selectedId == -1) // AGREGAR
                    {
                        controlesCopiables.AgregarCopiable(con);
                    }
                    else // EDITAR
                    {
                        controlesCopiables.EditarCopiable(con, selectedId);
                    }
                    controlesCopiables.DeseleccionarCopiable(out selectedId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        //
        // CLICK EN EL CONTENIDO DE UNA CELDA DE LA TABLA DE COPIABLES:
        // COPIAR - LEER - EDITAR - ELIMINAR
        private void dgv_copiables_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgv_copiables.Columns[e.ColumnIndex].Name == "SELECCIONAR")
            {
                dgv_copiables.EndEdit();
                return;
            }

            if (dgv_copiables.Columns[e.ColumnIndex].Name == "COPIAR")
            {
                controlesCopiables.CopiarContenidoCopiable(e);
            }

            if (dgv_copiables.Columns[e.ColumnIndex].Name == "LEER")
            {
                controlesCopiables.LeerCopiable(e);
            }

            if (dgv_copiables.Columns[e.ColumnIndex].Name == "EDITAR")
            {
                controlesCopiables.SeleccionarCopiable(e, out selectedId);
            }

            if (dgv_copiables.Columns[e.ColumnIndex].Name == "ELIMINAR")
            {
                controlesCopiables.EliminarCopiable(e, selectedId);
            }
        }
        private void dgv_copiables_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgv_copiables.Columns[e.ColumnIndex].Name == "SELECCIONAR")
            {
                controlesCopiables.AlternarSeleccionCopiable(e.RowIndex);
                return;
            }

            dgv_copiables.ClearSelection();
        }
        //
        // AL CLICK BOTÓN CANCELAR
        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            controlesCopiables.DeseleccionarCopiable(out selectedId);
        }
        //
        // AL CAMBIAR EL ÍNDICE DEL COMBO BOX DE FILTRAR POR CATEGORÍA
        private void cb_filtrarCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            controlesCopiables.CargarCopiables();
            // GUARDAR SELECCIÓN EN BLOC DE NOTAS
            File.WriteAllText(CB_CAT_PERMAPOSITION_PATH, cb_filtrarCategoria.SelectedValue.ToString());
        }
        //
        // DRAG AND DROP TEXTO
        private void txt_contenido_DragEnter(object sender, DragEventArgs e)
        {
            controlesCopiables.DragCopiable(e);
        }
        private void txt_contenido_DragDrop(object sender, DragEventArgs e)
        {
            controlesCopiables.DropCopiable(e, txt_contenido);
        }
        private void txt_nombre_DragEnter(object sender, DragEventArgs e)
        {
            controlesCopiables.DragCopiable(e);
        }
        private void txt_nombre_DragDrop(object sender, DragEventArgs e)
        {
            controlesCopiables.DropCopiable(e, txt_nombre);
        }
        // DRAG AND DROP TABLA
        private void dgv_copiables_DragEnter(object sender, DragEventArgs e)
        {
            controlesCopiables.DragCopiable(e);
        }
        private void dgv_copiables_DragDrop(object sender, DragEventArgs e)
        {
            controlesCopiables.DropCopiable(e, txt_contenido);
        }
        //
        //
        // EVENTOS MURAL
        //
        // AL CLICK EN EL BOTÓN DE CARPETAS
        private void btn_carpetas_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(MuralControlador.carpetaRaiz))
            {
                System.Diagnostics.Process.Start("explorer.exe", MuralControlador.carpetaRaiz);
            }
            else
            {
                MessageBox.Show("La carpeta raíz no existe.");
            }
        }
        //
        // AL CLICK EN EL BOTÓN DE AGREGAR CARPETAS
        private void btn_agregarCarpetas_Click(object sender, EventArgs e)
        {
            AgregarCarpeta agregarCarpetaForm = new AgregarCarpeta();
            MostrarDialogoModal(agregarCarpetaForm);
        }
        //
        // DRAG AND DROP MURAL
        private void flp_mural_DragEnter(object sender, DragEventArgs e)
        {
            controlesMural.Enter(e);
        }
        private void flp_mural_DragDrop(object sender, DragEventArgs e)
        {
            FileSystemEventHandler createdEvent = Watcher_Changed;
            string? carpetaSeleccionada = MuralControlador.ObtenerRutaCompletaSeleccionada(cb_carpetas);
            if (carpetaSeleccionada == null) return;
            controlesMural.Drop(e, flp_mural, carpetaSeleccionada, watcher, createdEvent);
        }
        //
        // AL CAMBIAR EL ÍNDICE DEL COMBO BOX DE CARPETAS
        public void cb_carpetas_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? carpetaSeleccionada = MuralControlador.ObtenerRutaCompletaSeleccionada(cb_carpetas);
            if (carpetaSeleccionada == null) return;

            controlesMural.CargarImagenesDeCarpeta(carpetaSeleccionada, flp_mural);
            File.WriteAllText(CB_CARPETAS_PERMAPOSITION_PATH, MuralControlador.ObtenerRutaRelativaSeleccionada(cb_carpetas) ?? "");
        }

        //
        //
        // MÉTODOS
        //
        //
        // CONFIGURACIÓN INICIAL DEL FORM
        private void ConfiguracionInicial()
        {
            CargarMedidasDesdeConfiguracion();
            pb_icon.Location = new Point(0, 0);
            this.Size = new Size(HMIN, WMIN);
            //this.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - this.Width - 10, 10);

            // CONFIGURADO EN DISEÑADOR
            //this.TopMost = true;
            //this.FormBorderStyle = FormBorderStyle.None;
            //this.ShowInTaskbar = false; 
            //this.StartPosition = FormStartPosition.Manual;
        }
        //
        // EXPANDE O ACHICA LA VENTANA SEGÚN SI EL MOUSE ESTÁ DENTRO DE ELLA (SE EJECUTA EN EL TIMER)
        private void MouseEnVentana()
        {
            if (ventanaFijada)
            {
                if (!maximized || Size.Width != WMAX || Size.Height != HMAX)
                {
                    RestaurarVentanaDesplegada();
                }

                return;
            }


            Rectangle bounds = this.Bounds;
            if (maximized) bounds.Inflate(50, 100);

            Rectangle screen = (Screen.PrimaryScreen ?? Screen.AllScreens[0]).WorkingArea;
            // MOUSE DENTRO DE LA VENTANA ?
            if (bounds.Contains(Cursor.Position))
            {
                // EXPANDE
                ActualizarAltoDesplegado();
                pb_icon.Visible = false;
                this.Size = new Size(WMAX, HMAX);
                UbicarVentanaDesplegada();
                AplicarLayoutPrincipal();
                maximized = true;
            }
            else
            {
                // ACHICA
                pb_icon.Visible = true;
                this.Size = new Size(WMIN, HMIN);
                int altura = Configuraciones.altura;
                switch (Configuraciones.posicion)
                {
                    case 0:
                        this.Location = new Point(screen.Right - this.Width - 10, screen.Top + altura);
                        break;
                    case 1:
                        this.Location = new Point(screen.Left + 10, screen.Top + altura);
                        break;
                }
                
                maximized = false;
            }
        }
        //
        // OCULTA O MUESTRA COSAS AL CAMBIAR EL TAMAÑO
        private void MostrarOcultarIcono()
        {
            pb_icon.Visible = Width <= WMIN + 5 && Height <= HMIN + 5;
        }
        //
        //
        //
        // WATCHER DE CARPETAS EN SISTEMA
        private void IniciarWatcherCarpetasMurales()
        {
            // Asegurar que la carpeta raíz exista
            controlesMural.VerificarOCrearCarpetaRaiz();

            watcher = new FileSystemWatcher(MuralControlador.carpetaRaiz);
            watcher.IncludeSubdirectories = true;
            watcher.NotifyFilter = NotifyFilters.DirectoryName | NotifyFilters.FileName;

            watcher.Created += Watcher_Changed;
            watcher.Deleted += Watcher_Changed;
            watcher.Renamed += Watcher_Changed;

            watcher.EnableRaisingEvents = true;
        }
        // EVENTO QUE TRIGGEREA CUANDO EL WATCHER DETECTA CAMBIOS EN LAS CARPETAS DE MURALES
        private void Watcher_Changed(object sender, FileSystemEventArgs e)
        {
            // Esto corre en otro hilo
            if (InvokeRequired)
            {
                BeginInvoke((MethodInvoker)(() => ActualizarMuralesPorDeteccionDeWatcher()));
            }
            else
            {
                ActualizarMuralesPorDeteccionDeWatcher();
            }
        }
        // ACCIÓN REALIZADA AL DETECTAR CAMBIOS EN LAS CARPETAS DE MURALES
        private void ActualizarMuralesPorDeteccionDeWatcher()
        {
            // ESTO TRIGGEREA CUANDO EL WATCHER DETECTA UN CAMBIO
            // GUARDA EL MURAL SELECCIONADO PARA SELECCIONARLO, SI AÚN EXISTE, DESPUÉS DE QUE SE ACTUALICE EL COMBO
            string? seleccionAnterior = MuralControlador.ObtenerRutaRelativaSeleccionada(cb_carpetas);

            // SE ACTUALIZA EL COMBO DESUSCRIBIENDO Y SUSCRIBIENDO EL EVENTO PARA QUE NO TRIGGEREE AL ASIGNARLE EL DATASOURCE
            controlesMural.CargarCarpetasEnCombo(cb_carpetas, CB_CARPETAS_PERMAPOSITION_PATH, flp_mural, cb_carpetas_SelectedIndexChanged);

            if (!MuralControlador.SeleccionarCarpetaPorRutaRelativa(cb_carpetas, seleccionAnterior) && cb_carpetas.Items.Count > 0)
            {
                // SINO, SI HAY AL MENOS UNA CARPETA, SE HACE UNA SELECCIÓN POR DEFECTO
                cb_carpetas.SelectedIndex = 0;
            }

            // SI HAY UN MURAL SELECCIONADO, SE RECARGAN LAS IMÁGENES
            string? carpetaSeleccionada = MuralControlador.ObtenerRutaCompletaSeleccionada(cb_carpetas);
            if (carpetaSeleccionada != null)
            {
                controlesMural.CargarImagenesDeCarpeta(carpetaSeleccionada, flp_mural);
            }
        }
        //
        //
        // TIMER GENERAL
        private void ConfiguracionTimer()
        {
            _timer = new Timer();
            _timer.Interval = 100;
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            controlesMural.VerificarOCrearCarpetaRaiz();

            MouseEnVentana();
        }

        private void btn_gestionarCategorias_Click(object sender, EventArgs e)
        {
            GestionarCategorias gestionarCategoriasForm = new GestionarCategorias(BaseDeDatosCopiables.stringConexion, cb_categoria, cb_filtrarCategoria, cb_filtrarCategoria_SelectedIndexChanged, CB_CAT_PERMAPOSITION_PATH, dgv_copiables);
            MostrarDialogoModal(gestionarCategoriasForm);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Configuraciones configuraciones = new Configuraciones();
            MostrarDialogoModal(configuraciones);
        }
    }
}


//
//
// TO DO LIST:
// - BÚSQUEDAS POR RANGOS DE FECHA
// - ARRASTRAR LA PESTAÑA
// - ANIMACIÓN DE ABRIR Y CERRAR
// - ÍCONO REDONDO
