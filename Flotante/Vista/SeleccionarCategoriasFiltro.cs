using System.Data;
using System.Data.SQLite;

namespace Flotante.Vista
{
    internal class SeleccionarCategoriasFiltro : Form
    {
        private readonly string stringConexion;
        private readonly DataGridView dgv_categorias = new DataGridView();
        private readonly Button btn_aceptar = new Button();
        private readonly Button btn_cancelar = new Button();

        public SeleccionarCategoriasFiltro(string stringConexion, IReadOnlyCollection<int> categoriasSeleccionadas)
        {
            this.stringConexion = stringConexion;
            CategoriasSeleccionadas = categoriasSeleccionadas.ToHashSet();

            ConfigurarFormulario();
            CargarCategorias();
        }

        public HashSet<int> CategoriasSeleccionadas { get; private set; }

        private void ConfigurarFormulario()
        {
            Text = "Seleccionar categor\u00EDas";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 420);
            TopMost = true;

            dgv_categorias.AllowUserToAddRows = false;
            dgv_categorias.AllowUserToDeleteRows = false;
            dgv_categorias.AllowUserToResizeRows = false;
            dgv_categorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_categorias.ColumnHeadersVisible = false;
            dgv_categorias.Location = new Point(12, 12);
            dgv_categorias.MultiSelect = false;
            dgv_categorias.ReadOnly = true;
            dgv_categorias.RowHeadersVisible = false;
            dgv_categorias.ScrollBars = ScrollBars.Vertical;
            dgv_categorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_categorias.Size = new Size(336, 360);
            dgv_categorias.CellClick += dgv_categorias_CellClick;

            btn_aceptar.Text = "Aceptar";
            btn_aceptar.Location = new Point(192, 386);
            btn_aceptar.Size = new Size(75, 23);
            btn_aceptar.Click += btn_aceptar_Click;

            btn_cancelar.Text = "Cancelar";
            btn_cancelar.Location = new Point(273, 386);
            btn_cancelar.Size = new Size(75, 23);
            btn_cancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;

            AcceptButton = btn_aceptar;
            CancelButton = btn_cancelar;

            Controls.Add(dgv_categorias);
            Controls.Add(btn_aceptar);
            Controls.Add(btn_cancelar);
        }

        private void CargarCategorias()
        {
            List<CategoriaInfo> categorias = LeerCategorias();

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("CHECK", typeof(bool));
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("NOMBRE", typeof(string));

            foreach (CategoriaInfo categoria in categorias.OrderBy(c => ObtenerRutaCategoria(c.Id, categorias)))
            {
                DataRow row = dataTable.NewRow();
                row["CHECK"] = CategoriasSeleccionadas.Contains(categoria.Id);
                row["ID"] = categoria.Id;
                row["NOMBRE"] = ObtenerRutaCategoria(categoria.Id, categorias);
                dataTable.Rows.Add(row);
            }

            dgv_categorias.DataSource = dataTable;
            dgv_categorias.Columns["ID"].Visible = false;
            dgv_categorias.Columns["CHECK"].FillWeight = 12;
            dgv_categorias.Columns["NOMBRE"].FillWeight = 88;
            dgv_categorias.Columns["NOMBRE"].ReadOnly = true;
        }

        private List<CategoriaInfo> LeerCategorias()
        {
            using SQLiteConnection con = new SQLiteConnection(stringConexion);
            con.Open();

            using SQLiteCommand cmd = new SQLiteCommand("SELECT id_categoria, nombre, id_categoria_padre FROM CATEGORIA", con);
            using SQLiteDataReader reader = cmd.ExecuteReader();

            List<CategoriaInfo> categorias = new List<CategoriaInfo>();
            while (reader.Read())
            {
                categorias.Add(new CategoriaInfo
                {
                    Id = Convert.ToInt32(reader["id_categoria"]),
                    Nombre = reader["nombre"].ToString() ?? "",
                    IdPadre = ObtenerIdCategoria(reader["id_categoria_padre"])
                });
            }

            return categorias;
        }

        private void dgv_categorias_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgv_categorias.Columns[e.ColumnIndex].Name != "CHECK")
            {
                return;
            }

            DataGridViewCell celda = dgv_categorias.Rows[e.RowIndex].Cells["CHECK"];
            celda.Value = !Convert.ToBoolean(celda.Value ?? false);
            dgv_categorias.EndEdit();
        }

        private void btn_aceptar_Click(object? sender, EventArgs e)
        {
            dgv_categorias.EndEdit();

            CategoriasSeleccionadas = dgv_categorias.Rows
                .Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow && Convert.ToBoolean(row.Cells["CHECK"].Value ?? false))
                .Select(row => Convert.ToInt32(row.Cells["ID"].Value))
                .ToHashSet();

            DialogResult = DialogResult.OK;
        }

        private static int? ObtenerIdCategoria(object? valor)
        {
            if (valor == null || valor == DBNull.Value)
            {
                return null;
            }

            return int.TryParse(valor.ToString(), out int id) && id > 0
                ? id
                : null;
        }

        private static string ObtenerRutaCategoria(int idCategoria, List<CategoriaInfo> categorias)
        {
            List<string> partes = new List<string>();
            CategoriaInfo? actual = categorias.FirstOrDefault(c => c.Id == idCategoria);
            HashSet<int> visitados = new HashSet<int>();

            while (actual != null && visitados.Add(actual.Id))
            {
                partes.Add(actual.Nombre);
                actual = actual.IdPadre.HasValue
                    ? categorias.FirstOrDefault(c => c.Id == actual.IdPadre.Value)
                    : null;
            }

            partes.Reverse();
            return partes.Count == 0 ? "" : string.Join(" / ", partes);
        }

        private sealed class CategoriaInfo
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = "";
            public int? IdPadre { get; set; }
        }
    }
}
