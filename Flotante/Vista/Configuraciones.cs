using Microsoft.Win32;
using System.Text.Json;

namespace Flotante.Vista
{
    public partial class Configuraciones : Form
    {
        public static int WMAX = 383;
        public static int HMAX = 750;
        public static int WMIN = 50;
        public static int HMIN = 50;

        private const int ANCHO_DESPLEGADO_MINIMO = 320;
        private const string RUN_KEY_PATH = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RUN_VALUE_NAME = "Flotante";

        public static string configPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Flotante",
            "config.json"
        );

        private ConfiguracionApp config;
        private bool cargandoControles;

        public static int posicion = 1;
        public static int altura = 10;
        public static bool iniciarConWindows = true;

        public Configuraciones()
        {
            InitializeComponent();

            cargandoControles = true;
            config = AplicarConfiguracionGlobal();

            tb_altura.Minimum = 10;
            Rectangle areaTrabajo = ObtenerAreaTrabajo();
            tb_altura.Maximum = Math.Max(tb_altura.Minimum, areaTrabajo.Height - 10);
            tb_altura.Value = altura;
            chk_iniciarWindows.Checked = iniciarConWindows;

            LlenarComboPosicion();
            cargandoControles = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoControles || cb_posicion.SelectedIndex < 0)
            {
                return;
            }

            config.Posicion = cb_posicion.SelectedIndex;
            posicion = config.Posicion;
            GuardarConfiguracion(config);
        }

        private void LlenarComboPosicion()
        {
            cb_posicion.Items.Clear();
            cb_posicion.Items.Add("Arriba - Derecha");
            cb_posicion.Items.Add("Arriba - Izquierda");

            cb_posicion.SelectedIndex = posicion;
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tb_altura_Scroll(object sender, EventArgs e)
        {
            config.Altura = tb_altura.Value;
            altura = config.Altura;
            GuardarConfiguracion(config);
        }

        private void chk_iniciarWindows_CheckedChanged(object sender, EventArgs e)
        {
            if (cargandoControles)
            {
                return;
            }

            config.IniciarConWindows = chk_iniciarWindows.Checked;
            iniciarConWindows = config.IniciarConWindows;
            GuardarConfiguracion(config);
            AplicarInicioConWindows(iniciarConWindows);
        }

        public static ConfiguracionApp AplicarConfiguracionGlobal()
        {
            ConfiguracionApp config = CargarConfiguracion();
            Rectangle areaTrabajo = ObtenerAreaTrabajo();
            bool cambio = false;

            posicion = config.Posicion;
            if (posicion < 0 || posicion > 1)
            {
                posicion = 1;
                config.Posicion = posicion;
                cambio = true;
            }

            altura = config.Altura;
            int alturaMaxima = Math.Max(10, areaTrabajo.Height - 10);
            if (altura < 10 || altura > alturaMaxima)
            {
                altura = 10;
                config.Altura = altura;
                cambio = true;
            }

            HMAX = areaTrabajo.Height;
            WMAX = NormalizarAnchoDesplegado(config.AnchoDesplegado);
            if (config.AnchoDesplegado != WMAX)
            {
                config.AnchoDesplegado = WMAX;
                cambio = true;
            }

            iniciarConWindows = config.IniciarConWindows;
            AplicarInicioConWindows(iniciarConWindows);

            if (cambio)
            {
                GuardarConfiguracion(config);
            }

            return config;
        }

        public static void GuardarAnchoDesplegado(int ancho)
        {
            ConfiguracionApp config = CargarConfiguracion();
            config.AnchoDesplegado = NormalizarAnchoDesplegado(ancho);
            WMAX = config.AnchoDesplegado;
            GuardarConfiguracion(config);
        }

        public static ConfiguracionApp CargarConfiguracion()
        {
            if (!File.Exists(configPath)) return new ConfiguracionApp();

            string json = File.ReadAllText(configPath);
            ConfiguracionApp config = JsonSerializer.Deserialize<ConfiguracionApp>(json) ?? new ConfiguracionApp();
            config.Ventanas ??= new List<VentanaConfig>();
            return config;
        }

        public static void GuardarConfiguracion(ConfiguracionApp config)
        {
            string? directorio = Path.GetDirectoryName(configPath);
            if (!string.IsNullOrEmpty(directorio))
            {
                Directory.CreateDirectory(directorio);
            }

            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(configPath, json);
        }

        private static int NormalizarAnchoDesplegado(int ancho)
        {
            Rectangle areaTrabajo = ObtenerAreaTrabajo();
            int anchoMaximo = Math.Max(ANCHO_DESPLEGADO_MINIMO, areaTrabajo.Width);
            return Math.Clamp(ancho, ANCHO_DESPLEGADO_MINIMO, anchoMaximo);
        }

        private static Rectangle ObtenerAreaTrabajo()
        {
            return Screen.PrimaryScreen?.WorkingArea ?? SystemInformation.WorkingArea;
        }

        private static void AplicarInicioConWindows(bool habilitado)
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RUN_KEY_PATH, true) ??
                    Registry.CurrentUser.CreateSubKey(RUN_KEY_PATH, true);

                if (key == null)
                {
                    return;
                }

                if (habilitado)
                {
                    key.SetValue(RUN_VALUE_NAME, $"\"{Application.ExecutablePath}\"");
                }
                else
                {
                    key.DeleteValue(RUN_VALUE_NAME, false);
                }
            }
            catch
            {
            }
        }
    }

    public class VentanaConfig
    {
        public int Id { get; set; }
        public int Alto { get; set; }
        public int Ancho { get; set; }
    }

    public class ConfiguracionApp
    {
        public int Posicion { get; set; } = 1;
        public int Altura { get; set; } = 10;
        public int AnchoDesplegado { get; set; } = 383;
        public bool IniciarConWindows { get; set; } = true;
        public List<VentanaConfig> Ventanas { get; set; } = new List<VentanaConfig>();
    }
}
