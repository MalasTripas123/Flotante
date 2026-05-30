using Flotante.Controlador;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flotante.Vista
{
    public partial class Leer : Form
    {
        private string stringConexion;

        

        int id;
        CopiablesControlador controlesCopiables;

        public Leer(string texto, int id, string nombre, ComboBox filtrarPorCategorias, string stringConexion, DataGridView copiables)
        {
            this.stringConexion = stringConexion;
            this.id = id;
            controlesCopiables = new CopiablesControlador(filtrarPorCategorias, stringConexion, copiables);

            InitializeComponent();
            txt_leer.Text = texto;
            txt_leer.Select(txt_leer.Text.ToString().Length, 0);
            
            lbl_nombre.Text = nombre;

            var config = CargarConfig();
            var ventana = config.Ventanas.FirstOrDefault(v => v.Id == id);
            if (ventana != null)
            {
                if (ventana.Alto > 0) this.Height = ventana.Alto;
                if (ventana.Ancho > 0) this.Width = ventana.Ancho;
            }
        }

        private void Leer_ResizeEnd(object sender, EventArgs e)
        {
            GuardarTamanoActual();
        }


        private void btn_reestablecerTamaño_Click(object sender, EventArgs e)
        {
            this.Height = 712;
            this.Width = 570;
            this.CenterToScreen();

            GuardarTamanoActual();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            GuardarTamanoActual();
            base.OnFormClosing(e);
        }

        private void GuardarTamanoActual()
        {
            if (this.WindowState != FormWindowState.Normal)
            {
                return;
            }

            var config = CargarConfig();
            var ventana = config.Ventanas.FirstOrDefault(v => v.Id == id);

            if (ventana == null)
            {
                ventana = new VentanaConfig { Id = id };
                config.Ventanas.Add(ventana);
            }

            ventana.Alto = this.Height;
            ventana.Ancho = this.Width;

            GuardarConfig(config);
        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection con = new SQLiteConnection(stringConexion))
            {
                try
                {
                    con.Open();

                    string query = "UPDATE COPIABLES SET contenido=@contenido WHERE id=@id";
                    SQLiteCommand cmd = new SQLiteCommand(query, con);
                    cmd.Parameters.AddWithValue("@contenido", txt_leer.Text);
                    cmd.Parameters.AddWithValue("@id", id.ToString());
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        controlesCopiables.CargarCopiables();
                        MessageBox.Show("Copiable editado");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
                }
            }
        }



        private ConfiguracionApp CargarConfig()
        {
            if (!File.Exists(Configuraciones.configPath)) return new ConfiguracionApp();

            string json = File.ReadAllText(Configuraciones.configPath);
            ConfiguracionApp config = JsonSerializer.Deserialize<ConfiguracionApp>(json) ?? new ConfiguracionApp();
            config.Ventanas ??= new List<VentanaConfig>();
            return config;
        }

        private void GuardarConfig(ConfiguracionApp config)
        {
            string? directorio = Path.GetDirectoryName(Configuraciones.configPath);
            if (!string.IsNullOrEmpty(directorio))
            {
                Directory.CreateDirectory(directorio);
            }

            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Configuraciones.configPath, json);
        }


    }


}
