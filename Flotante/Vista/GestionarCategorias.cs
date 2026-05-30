using Flotante.Controlador;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flotante.Vista
{
    public partial class GestionarCategorias : Form
    {
        CopiablesControlador controlesCopiables;

        EventHandler eh;
        ComboBox cb_categoria;
        ComboBox cb_filtrarCategoria;
        string CB_CAT_PERMAPOSITION_PATH;
        private string stringConexion;

        private int selectedId = -1;
        private ComboBox cb_categoriaPadre = new ComboBox();
        private Label lbl_categoriaPadre = new Label();

        private sealed class CategoriaInfo
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = "";
            public int? IdPadre { get; set; }
        }

        public GestionarCategorias(string stringConexion, ComboBox cb_categoria, ComboBox cb_filtrarCategoria, EventHandler eh, string CB_CAT_PERMAPOSITION_PATH, DataGridView dgv_copiables)
        {
            InitializeComponent();
            ConfigurarControlesJerarquia();

            controlesCopiables = new CopiablesControlador(cb_filtrarCategoria, stringConexion, dgv_copiables);
            this.eh = eh;
            this.cb_categoria = cb_categoria;
            this.cb_filtrarCategoria = cb_filtrarCategoria;
            this.CB_CAT_PERMAPOSITION_PATH = CB_CAT_PERMAPOSITION_PATH;

            this.stringConexion = stringConexion;
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            if (selectedId != -1)
            {
                DeseleccionarCategoria();
            }
            else this.Close();
        }

        private void btn_agregarEditar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txt_nombre.Text)) return;


            using (SQLiteConnection con = new SQLiteConnection(stringConexion))
            {
                try
                {
                    con.Open();

                    string query = "";
                    int? idPadreSeleccionado = ObtenerIdCategoriaPadreSeleccionada();
                    if (selectedId == -1)
                    {
                        query = "INSERT INTO CATEGORIA (nombre, id_categoria_padre) VALUES (@nombre, @id_categoria_padre)";
                    }
                    else
                    {
                        if (idPadreSeleccionado == selectedId ||
                            idPadreSeleccionado.HasValue &&
                            EsDescendienteDe(idPadreSeleccionado.Value, selectedId, CargarCategorias(con)))
                        {
                            MessageBox.Show("Una categoría no puede quedar dentro de sí misma ni de una subcategoría propia.");
                            return;
                        }

                        query = "UPDATE CATEGORIA SET nombre=@nombre, id_categoria_padre=@id_categoria_padre WHERE id_categoria=@id";
                    }

                    SQLiteCommand cmd = new SQLiteCommand(query, con);
                    cmd.Parameters.AddWithValue("@nombre", txt_nombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@id_categoria_padre", idPadreSeleccionado.HasValue
                        ? idPadreSeleccionado.Value
                        : (object)DBNull.Value);
                    if (selectedId != -1) cmd.Parameters.AddWithValue("@id", selectedId);

                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        RefrescarDespuesDeCambios();
                        DeseleccionarCategoria();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void dgv_categorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgv_categorias.Columns[e.ColumnIndex].Name == "CHECK")
            {
                dgv_categorias.EndEdit();
                return;
            }

            dgv_categorias.ClearSelection();

            btn_agregarEditar.Text = "Editar";
            btn_agregarEditar.Image = Properties.Resources.Editar_Cian;
            selectedId = Convert.ToInt32(dgv_categorias.Rows[e.RowIndex].Cells["ID"].Value);
            txt_nombre.Text = dgv_categorias.Rows[e.RowIndex].Cells["NOMBRE_REAL"].Value.ToString();
            CargarComboCategoriaPadre();
            int? idPadre = ObtenerIdCategoria(dgv_categorias.Rows[e.RowIndex].Cells["ID_PADRE"].Value);
            cb_categoriaPadre.SelectedValue = idPadre ?? 0;


        }

        private void GestionarCategorias_Load(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void DeseleccionarCategoria()
        {
            btn_agregarEditar.Text = "Agregar";
            btn_agregarEditar.Image = Properties.Resources.add2;
            txt_nombre.Clear();
            txt_nombre.Select();
            selectedId = -1;
            CargarComboCategoriaPadre();
        }

        private void CargarCategorias()
        {
            using (SQLiteConnection con = new SQLiteConnection(stringConexion))
            {
                try
                {
                    con.Open();

                    List<CategoriaInfo> categorias = CargarCategorias(con);
                    DataTable dataTable = new DataTable();
                    dataTable.Columns.Add("ID", typeof(int));
                    dataTable.Columns.Add("NOMBRE", typeof(string));
                    dataTable.Columns.Add("NOMBRE_REAL", typeof(string));
                    dataTable.Columns.Add("ID_PADRE", typeof(int));

                    foreach (CategoriaInfo categoria in categorias.OrderBy(c => ObtenerRutaCategoria(c.Id, categorias)))
                    {
                        DataRow row = dataTable.NewRow();
                        row["ID"] = categoria.Id;
                        row["NOMBRE"] = ObtenerRutaCategoria(categoria.Id, categorias);
                        row["NOMBRE_REAL"] = categoria.Nombre;
                        row["ID_PADRE"] = categoria.IdPadre.HasValue ? categoria.IdPadre.Value : DBNull.Value;
                        dataTable.Rows.Add(row);
                    }

                    dgv_categorias.DataSource = dataTable;

                    dgv_categorias.Columns["NOMBRE"].ReadOnly = true;
                    dgv_categorias.Columns["ID"].Visible = false;
                    dgv_categorias.Columns["NOMBRE_REAL"].Visible = false;
                    dgv_categorias.Columns["ID_PADRE"].Visible = false;

                    if (!dgv_categorias.Columns.Contains("CHECK"))
                    {
                        DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
                        chkCol.HeaderText = "";
                        chkCol.Name = "CHECK";
                        chkCol.ReadOnly = false; // Permitir que el usuario marque/desmarque

                        // Agregarla al DataGridView
                        dgv_categorias.Columns.Add(chkCol);
                    }
                    else
                    {
                        dgv_categorias.Columns["CHECK"].DisplayIndex = dgv_categorias.Columns.Count - 1;
                    }

                    dgv_categorias.Columns["NOMBRE"].FillWeight = 70;
                    dgv_categorias.Columns["CHECK"].FillWeight = 30;
                    CargarComboCategoriaPadre();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void ConfigurarControlesJerarquia()
        {
            ClientSize = new Size(316, 390);
            label1.Text = "Categorías y subcategorías";
            dgv_categorias.Size = new Size(292, 236);
            btn_eliminar.Location = new Point(149, 12);
            btn_eliminar.Size = new Size(155, 23);

            txt_nombre.Location = new Point(12, 302);
            txt_nombre.Size = new Size(178, 23);
            btn_agregarEditar.Location = new Point(196, 302);
            btn_cancelar.Location = new Point(229, 355);

            lbl_categoriaPadre.AutoSize = true;
            lbl_categoriaPadre.Location = new Point(12, 282);
            lbl_categoriaPadre.Text = "Nombre";

            Label lbl_dentroDe = new Label
            {
                AutoSize = true,
                Location = new Point(12, 332),
                Text = "Dentro de"
            };

            cb_categoriaPadre.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_categoriaPadre.Location = new Point(78, 328);
            cb_categoriaPadre.Size = new Size(226, 23);

            Controls.Add(lbl_categoriaPadre);
            Controls.Add(lbl_dentroDe);
            Controls.Add(cb_categoriaPadre);
        }

        private void CargarComboCategoriaPadre()
        {
            using SQLiteConnection con = new SQLiteConnection(stringConexion);
            con.Open();

            List<CategoriaInfo> categorias = CargarCategorias(con);
            HashSet<int> excluidas = selectedId == -1
                ? new HashSet<int>()
                : ObtenerCategoriaYDescendientes(selectedId, categorias).ToHashSet();

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("NOMBRE", typeof(string));

            DataRow raiz = dataTable.NewRow();
            raiz["ID"] = 0;
            raiz["NOMBRE"] = "Sin categoría superior";
            dataTable.Rows.Add(raiz);

            foreach (CategoriaInfo categoria in categorias
                .Where(c => !excluidas.Contains(c.Id))
                .OrderBy(c => ObtenerRutaCategoria(c.Id, categorias)))
            {
                DataRow row = dataTable.NewRow();
                row["ID"] = categoria.Id;
                row["NOMBRE"] = ObtenerRutaCategoria(categoria.Id, categorias);
                dataTable.Rows.Add(row);
            }

            cb_categoriaPadre.DataSource = dataTable;
            cb_categoriaPadre.DisplayMember = "NOMBRE";
            cb_categoriaPadre.ValueMember = "ID";
        }

        private int? ObtenerIdCategoriaPadreSeleccionada()
        {
            if (cb_categoriaPadre.SelectedValue == null ||
                !int.TryParse(cb_categoriaPadre.SelectedValue.ToString(), out int id) ||
                id == 0)
            {
                return null;
            }

            return id;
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

        private static List<CategoriaInfo> CargarCategorias(SQLiteConnection con)
        {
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

        private static List<int> ObtenerCategoriaYDescendientes(int idCategoria, List<CategoriaInfo> categorias)
        {
            List<int> ids = new List<int> { idCategoria };
            for (int i = 0; i < ids.Count; i++)
            {
                int idActual = ids[i];
                ids.AddRange(categorias
                    .Where(c => c.IdPadre == idActual)
                    .Select(c => c.Id));
            }

            return ids;
        }

        private static bool EsDescendienteDe(int posibleDescendiente, int posiblePadre, List<CategoriaInfo> categorias)
        {
            return ObtenerCategoriaYDescendientes(posiblePadre, categorias).Contains(posibleDescendiente);
        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            dgv_categorias.EndEdit();

            DialogResult dr = MessageBox.Show("¿Seguro que quieres eliminar las categorías seleccionadas?\n\n" +
                "Esto eliminará también sus subcategorías y quitará esas categorías de los copiables asociados.", "Eliminar categorías", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.No) return;

            List<int> seleccionadas = new List<int>();
            foreach (DataGridViewRow fila in dgv_categorias.Rows)
            {
                if (fila.IsNewRow) continue;

                if (Convert.ToBoolean(fila.Cells["CHECK"].EditedFormattedValue ?? fila.Cells["CHECK"].Value ?? false) &&
                    int.TryParse(fila.Cells["ID"].Value?.ToString(), out int id))
                {
                    seleccionadas.Add(id);
                }
            }

            if (seleccionadas.Count == 0)
            {
                return;
            }

            int eliminados = 0;
            using (SQLiteConnection con = new SQLiteConnection(stringConexion))
            {
                try
                {
                    con.Open();
                    List<CategoriaInfo> categorias = CargarCategorias(con);
                    List<int> idsAEliminar = seleccionadas
                        .SelectMany(id => ObtenerCategoriaYDescendientes(id, categorias))
                        .Distinct()
                        .OrderByDescending(id => ObtenerRutaCategoria(id, categorias).Count(c => c == '/'))
                        .ToList();

                    using SQLiteTransaction tx = con.BeginTransaction();

                    foreach (int id in idsAEliminar)
                    {
                        SQLiteCommand limpiarCopiables = new SQLiteCommand("UPDATE COPIABLES SET id_categoria=NULL WHERE id_categoria=@id", con, tx);
                        limpiarCopiables.Parameters.AddWithValue("@id", id);
                        limpiarCopiables.ExecuteNonQuery();

                        SQLiteCommand eliminarCategoria = new SQLiteCommand("DELETE FROM CATEGORIA WHERE id_categoria=@id", con, tx);
                        eliminarCategoria.Parameters.AddWithValue("@id", id);
                        eliminados += eliminarCategoria.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            if (eliminados > 0)
            {
                RefrescarDespuesDeCambios();
                DeseleccionarCategoria();
            }
        }

        private void RefrescarDespuesDeCambios()
        {
            CargarCategorias();
            controlesCopiables.CargarCopiables();
            controlesCopiables.CargarComboCategoriasCopiables(cb_categoria, "Sin categoría");
            cb_filtrarCategoria.SelectedIndexChanged -= eh;
            controlesCopiables.CargarComboCategoriasCopiables(cb_filtrarCategoria, "Todas las categorías");
            controlesCopiables.SeleccionGuardadaFiltrarCategoriaCopiables(CB_CAT_PERMAPOSITION_PATH);
            cb_filtrarCategoria.SelectedIndexChanged += eh;
        }
    }
}
