using Flotante.Controlador;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flotante.Vista
{
    public partial class AgregarCarpeta : Form
    {
        public AgregarCarpeta()
        {
            InitializeComponent();
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            string nombreCarpeta = txt_nombreCarpeta.Text.Trim();
            if (string.IsNullOrEmpty(nombreCarpeta)) return;
            string carpetaCreada = MuralControlador.carpetaRaiz + @"\" + nombreCarpeta;
            if (!Directory.Exists(carpetaCreada))
            {
                Directory.CreateDirectory(carpetaCreada);
                this.Close();
            }
            else MessageBox.Show("La carpeta ya existe.");

        }

        private void txt_nombreCarpeta_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == (char)Keys.Enter)
            //{
            //    btn_agregar.PerformClick();
            //    e.Handled = true;
            //}
        }
    }
}
