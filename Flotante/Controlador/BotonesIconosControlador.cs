using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flotante.Controlador
{
    internal class BotonesIconosControlador
    {
        private readonly (string name, Image icon)[] botones = new[]
        {
            ("COPIAR", (Image)Flotante.Properties.Resources.Copiar_Azul),
            ("LEER", (Image)Flotante.Properties.Resources.Read_16_Morado),
            ("EDITAR", (Image)Flotante.Properties.Resources.Editar_Cian),
            ("ELIMINAR", (Image)Flotante.Properties.Resources.eliminar)
        };


        public BotonesIconosControlador()
        {

        }

        //
        // CREAR LOS BOTONES EN LA DGV
        public void CrearBotones(DataGridView dgv)
        {
            foreach (var (name, icon) in botones)
            {
                if (!dgv.Columns.Contains(name))
                {
                    var col = new DataGridViewButtonColumn
                    {
                        Name = name,
                        HeaderText = "",
                        Text = "",
                        UseColumnTextForButtonValue = true,
                        CellTemplate = new Modelo.BotonesIconos(icon)
                    };
                    dgv.Columns.Add(col);
                }
                dgv.Columns[name].DisplayIndex = dgv.Columns.Count - 1;
            }
        }
    }
}
