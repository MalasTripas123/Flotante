using Flotante.Vista;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flotante.Controlador
{
    internal class CopiablesControlador
    {
        public const int ValorFiltroVariasCategorias = -1;

        Notificaciones notificaciones;

        TextBox nombre;
        TextBox contenido;
        ComboBox comboCategorias;
        DataGridView copiables;
        string stringConexion;
        GroupBox grupoAgregarEditar;
        Button agregarEditar;
        Button cancelar;
        ComboBox filtrarPorCategorias;
        Label lbl_notificaciones;

        private sealed class CategoriaInfo
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = "";
            public int? IdPadre { get; set; }
        }

        public CopiablesControlador(ComboBox filtrarPorCategorias, string stringConexion, DataGridView copiables)
        {
            this.filtrarPorCategorias = filtrarPorCategorias;
            this.stringConexion = stringConexion;
            this.copiables = copiables;
        }
        public CopiablesControlador(
            TextBox nombre, 
            TextBox contenido, 
            ComboBox comboCategorias, 
            DataGridView copiables, 
            string stringConexion, 
            GroupBox grupoAgregarEditar, 
            Button agregarEditar, 
            Button cancelar, 
            ComboBox filtrarPorCategorias,
            Label lbl_notificaciones)
        {
            this.nombre = nombre;
            this.contenido = contenido;
            this.comboCategorias = comboCategorias;
            this.copiables = copiables;
            this.stringConexion = stringConexion;
            this.grupoAgregarEditar = grupoAgregarEditar;
            this.agregarEditar = agregarEditar;
            this.cancelar = cancelar;
            this.filtrarPorCategorias = filtrarPorCategorias;
            this.lbl_notificaciones = lbl_notificaciones;
            notificaciones = new Notificaciones(lbl_notificaciones);
        }

        //
        // CARGAR COPIABLES EN DGV
        public void CargarCopiables()
        {
            using (SQLiteConnection con = new SQLiteConnection(stringConexion))
            {
                try
                {
                    con.Open();
                    List<CategoriaInfo> categorias = CargarCategorias(con);
                    bool filtraVariasCategorias = EsFiltroVariasCategoriasSeleccionado();
                    int? idCategoriaFiltro = filtraVariasCategorias ? null : ObtenerIdCategoriaFiltro();
                    bool filtraCategoria = idCategoriaFiltro.HasValue;
                    int idFiltro = idCategoriaFiltro.GetValueOrDefault();
                    bool muestraSubcategoria = filtraCategoria &&
                        TieneSubcategorias(idFiltro, categorias);

                    List<int> idsFiltrados = ObtenerIdsCategoriaFiltrados(idCategoriaFiltro, filtraVariasCategorias, categorias);

                    string filtroCategoria = "";
                    if (filtraCategoria || filtraVariasCategorias)
                    {
                        filtroCategoria = idsFiltrados.Count == 0
                            ? " WHERE 1 = 0 "
                            : $" WHERE c.id_categoria IN ({CrearParametros(idsFiltrados, "@cat")}) ";
                    }

                    string query = "SELECT " +
                        "c.id AS ID, " +
                        "c.nombre AS NOMBRE, " +
                        "c.contenido AS CONTENIDO, " +
                        "c.id_categoria AS ID_CATEGORIA " +
                        "FROM COPIABLES c " + filtroCategoria;

                    SQLiteCommand cmd = new SQLiteCommand(query, con);
                    if ((filtraCategoria || filtraVariasCategorias) && idsFiltrados.Count > 0)
                    {
                        for (int i = 0; i < idsFiltrados.Count; i++)
                        {
                            cmd.Parameters.AddWithValue($"@cat{i}", idsFiltrados[i]);
                        }
                    }

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataTable.Columns.Add("CATEGORIA", typeof(string));
                    dataTable.Columns.Add("SUBCATEGORIA", typeof(string));

                    foreach (DataRow row in dataTable.Rows)
                    {
                        int? idCategoria = ObtenerIdCategoria(row["ID_CATEGORIA"]);
                        row["CATEGORIA"] = idCategoria.HasValue
                            ? ObtenerRutaCategoria(idCategoria.Value, categorias)
                            : "Sin categoría";
                        row["SUBCATEGORIA"] = filtraCategoria && idCategoria.HasValue
                            ? ObtenerRutaSubcategoria(idCategoria.Value, idFiltro, categorias)
                            : "";
                    }

                    copiables.DataSource = dataTable;

                    copiables.Columns["ID"].Visible = false;
                    copiables.Columns["ID_CATEGORIA"].Visible = false;
                    copiables.Columns["CATEGORIA"].Visible = !filtraCategoria || filtraVariasCategorias;
                    copiables.Columns["SUBCATEGORIA"].Visible = muestraSubcategoria;
                    AsegurarColumnaSeleccion();
                    PesosColumnasCopiables();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            copiables.ClearSelection();
        }
        //
        // AGREGAR COPIABLE
        public void AgregarCopiable(SQLiteConnection con)
        {
            string id_categoria = comboCategorias.SelectedIndex != 0 ? "id_categoria," : "";
            string categoria = comboCategorias.SelectedIndex != 0 ? "@id_categoria," : "";
            string query = "INSERT INTO COPIABLES (nombre, contenido, " + id_categoria + " fecha_agregado) VALUES (@nombre, @contenido, " + categoria + " @fecha_agregado)";
            SQLiteCommand comm = new SQLiteCommand(query, con);
            comm.Parameters.AddWithValue("nombre", nombre.Text);
            comm.Parameters.AddWithValue("contenido", contenido.Text);
            comm.Parameters.AddWithValue("id_categoria", comboCategorias.SelectedValue.ToString());
            comm.Parameters.AddWithValue("fecha_agregado", DateTime.Today);

            int rowsAffected = comm.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                CargarCopiables();
                notificaciones.Notificacion("Copiable agregado");
            }
        }
        //
        // SELECCIONAR COPIABLE PARA EDITAR
        public void SeleccionarCopiable(DataGridViewCellEventArgs e, out int selectedId)
        {
            grupoAgregarEditar.Text = "Editar copiable";
            nombre.Text = copiables.Rows[e.RowIndex].Cells["NOMBRE"].Value.ToString();
            contenido.Text = copiables.Rows[e.RowIndex].Cells["CONTENIDO"].Value.ToString();
            int? idCategoria = ObtenerIdCategoria(copiables.Rows[e.RowIndex].Cells["ID_CATEGORIA"].Value);
            if (idCategoria.HasValue)
            {
                comboCategorias.SelectedValue = idCategoria.Value;
            }
            else
            {
                comboCategorias.SelectedIndex = 0;
            }

            agregarEditar.Text = "Editar";
            agregarEditar.Image = Properties.Resources.Editar_Cian;
            cancelar.Enabled = true;
            selectedId = Convert.ToInt32(copiables.Rows[e.RowIndex].Cells["ID"].Value);
        }
        //
        // EDITAR COPIABLE
        public void EditarCopiable(SQLiteConnection con, int selectedId)
        {
            string query = "UPDATE COPIABLES SET nombre=@nombre, contenido=@contenido, id_categoria=@id_categoria WHERE id=@id;";
            SQLiteCommand comm = new SQLiteCommand(query, con);
            comm.Parameters.AddWithValue("nombre", nombre.Text);
            comm.Parameters.AddWithValue("contenido", contenido.Text);
            comm.Parameters.AddWithValue("id_categoria", comboCategorias.SelectedIndex != 0 ? comboCategorias.SelectedValue : DBNull.Value);
            comm.Parameters.AddWithValue("id", selectedId);

            int rowsAffected = comm.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                CargarCopiables();
                notificaciones.Notificacion("Copiable editado");
            }
        }
        //
        // COPIAR CONTENIDO DE COPIABLE
        public void CopiarContenidoCopiable(DataGridViewCellEventArgs e)
        {
            Clipboard.SetText(copiables.Rows[e.RowIndex].Cells["CONTENIDO"].Value.ToString());
            notificaciones.Notificacion("Contenido copiado al portapapeles");
        }
        //
        // LEER COPIABLE
        public void LeerCopiable(DataGridViewCellEventArgs e)
        {
            string texto = copiables.Rows[e.RowIndex].Cells["CONTENIDO"].Value.ToString();
            int id = Convert.ToInt32(copiables.Rows[e.RowIndex].Cells["ID"].Value);
            string nombre = copiables.Rows[e.RowIndex].Cells["NOMBRE"].Value.ToString();
            Leer leerForm = new Leer(texto, id, nombre, filtrarPorCategorias, stringConexion, copiables);
            leerForm.Show();
        }
        //
        // ELIMINAR COPIABLE
        public void EliminarCopiable(DataGridViewCellEventArgs e, int selectedId)
        {
            DialogResult dr = MessageBox.Show("¿Está seguro de eliminar este copiable?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.No)
            {
                return;
            }
            selectedId = Convert.ToInt32(copiables.Rows[e.RowIndex].Cells["ID"].Value);

            using (SQLiteConnection con = new SQLiteConnection(stringConexion))
            {
                try
                {
                    con.Open();
                    string query = "DELETE FROM COPIABLES WHERE id=@id;";
                    SQLiteCommand comm = new SQLiteCommand(query, con);
                    comm.Parameters.AddWithValue("id", selectedId);

                    int rowsAffected = comm.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        CargarCopiables();
                        notificaciones.Notificacion("Copiable eliminado");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        //
        // DESELECCIONAR COPIABLE
        public void DeseleccionarCopiable(out int selectedId)
        {
            grupoAgregarEditar.Text = "Añadir nuevo copiable";
            nombre.Text = "";
            contenido.Text = "";
            comboCategorias.SelectedIndex = 0;
            agregarEditar.Text = "Agregar";
            agregarEditar.Image = Properties.Resources.add;
            cancelar.Enabled = false;
            selectedId = -1;
        }
        //
        // DRAG COPIABLE
        public void DragCopiable(DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }
        //
        // DROP COPIABLE
        public void DropCopiable(DragEventArgs e, TextBox target)
        {
            string texto = (string)e.Data.GetData(DataFormats.Text);
            target.Text = texto;
            target.Select(target.Text.Length, 0);
        }

        //
        // VALIDACION DE COPIABLES
        public bool ValidarDatosCopiable()
        {
            if (string.IsNullOrEmpty(nombre.Text))
            {
                //MessageBox.Show("El nombre no puede quedar vacío.", "Nombre vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                notificaciones.Notificacion("El nombre no puede quedar vacío.");
                nombre.Focus();
                return false;
            }
            if (nombre.Text.Length > 40)
            {
                //MessageBox.Show("El nombre no puede superar los 40 caracteres.", "Nombre muy largo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                notificaciones.Notificacion("El nombre no puede superar los 40 caracteres.");
                nombre.Focus();
                nombre.SelectAll();
                return false;
            }
            if (string.IsNullOrEmpty(contenido.Text))
            {
                //MessageBox.Show("El contenido copiable no puede quedar vacío.", "Contenido vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                notificaciones.Notificacion("El contenido copiable no puede quedar vacío.");
                contenido.Focus();
                return false;
            }
            if (contenido.Text.Length > 5001)
            {
                //MessageBox.Show("El contenido copiable no puede superar los 5000 caracteres.", "Contenido muy largo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                notificaciones.Notificacion("El contenido copiable no puede superar los 5000 caracteres.");
                contenido.Focus();
                contenido.SelectAll();
                return false;
            }
            //if (comboCategorias.SelectedIndex == 0)
            //{
            //    //MessageBox.Show("Debe seleccionar una categoría o agregar una nueva.", "Seleccione categoría", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    notificaciones.Notificacion("Debe seleccionar una categoría o agregar una nueva.");
            //    comboCategorias.Focus();
            //    return false;
            //}

            return true;
        }
        //
        // CARGAR CATEGORIAS DE COPIABLES EN COMBO BOX
        public void CargarComboCategoriasCopiables(ComboBox comboCargado, string primeraOpcion)
        {
            using (SQLiteConnection con = new SQLiteConnection(stringConexion))
            {
                try
                {
                    con.Open();

                    string query = "SELECT id_categoria ID, nombre NOMBRE, id_categoria_padre ID_PADRE FROM CATEGORIA";
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, con);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    List<CategoriaInfo> categorias = dataTable.AsEnumerable()
                        .Select(row => new CategoriaInfo
                        {
                            Id = Convert.ToInt32(row["ID"]),
                            Nombre = row["NOMBRE"].ToString() ?? "",
                            IdPadre = ObtenerIdCategoria(row["ID_PADRE"])
                        })
                        .ToList();

                    DataTable dataCombo = new DataTable();
                    dataCombo.Columns.Add("ID", typeof(int));
                    dataCombo.Columns.Add("NOMBRE", typeof(string));

                    DataRow fila = dataCombo.NewRow();
                    fila["ID"] = 0;
                    fila["NOMBRE"] = primeraOpcion;
                    dataCombo.Rows.Add(fila);

                    if (primeraOpcion == "Todas las categorías")
                    {
                        DataRow variasCategorias = dataCombo.NewRow();
                        variasCategorias["ID"] = ValorFiltroVariasCategorias;
                        variasCategorias["NOMBRE"] = "Mostrar varias categor\u00EDas";
                        dataCombo.Rows.Add(variasCategorias);
                    }

                    foreach (CategoriaInfo categoria in categorias.OrderBy(c => ObtenerRutaCategoria(c.Id, categorias)))
                    {
                        DataRow filaCategoria = dataCombo.NewRow();
                        filaCategoria["ID"] = categoria.Id;
                        filaCategoria["NOMBRE"] = ObtenerRutaCategoria(categoria.Id, categorias);
                        dataCombo.Rows.Add(filaCategoria);
                    }

                    comboCargado.DataSource = dataCombo;
                    comboCargado.DisplayMember = "NOMBRE";
                    comboCargado.ValueMember = "ID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        //
        // RESCATA DE UN BLOC DE NOTAS LA ÚLTIMA CATEGORÍA DE COPIABLE PUESTA EN EL FILTRO
        public void SeleccionGuardadaFiltrarCategoriaCopiables(string CB_CAT_PERMAPOSITION_PATH)
        {
            // Leer el contenido
            string contenido = File.ReadAllText(CB_CAT_PERMAPOSITION_PATH);
            int contParsed;
            if (int.TryParse(contenido, out contParsed))
            {
                filtrarPorCategorias.SelectedValue = contParsed;
            }
            else
            {
                filtrarPorCategorias.SelectedIndex = 0;
            }
        }

        public void EliminarCopiablesSeleccionados()
        {
            copiables.EndEdit();

            List<int> ids = new List<int>();
            foreach (DataGridViewRow fila in copiables.Rows)
            {
                if (fila.IsNewRow || !copiables.Columns.Contains("SELECCIONAR"))
                {
                    continue;
                }

                bool seleccionado = Convert.ToBoolean(fila.Cells["SELECCIONAR"].EditedFormattedValue ?? fila.Cells["SELECCIONAR"].Value ?? false);
                if (seleccionado && int.TryParse(fila.Cells["ID"].Value?.ToString(), out int id))
                {
                    ids.Add(id);
                }
            }

            if (ids.Count == 0)
            {
                notificaciones?.Notificacion("No hay copiables seleccionados");
                return;
            }

            DialogResult dr = MessageBox.Show(
                $"¿Seguro que quieres eliminar {ids.Count} copiable(s) seleccionado(s)?",
                "Eliminar copiables",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr == DialogResult.No)
            {
                return;
            }

            using SQLiteConnection con = new SQLiteConnection(stringConexion);
            con.Open();
            using SQLiteTransaction tx = con.BeginTransaction();

            foreach (int id in ids)
            {
                using SQLiteCommand cmd = new SQLiteCommand("DELETE FROM COPIABLES WHERE id=@id", con, tx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            CargarCopiables();
            notificaciones?.Notificacion("Copiables eliminados");
        }

        public void AlternarSeleccionCopiable(int rowIndex)
        {
            if (rowIndex < 0 ||
                !copiables.Columns.Contains("SELECCIONAR") ||
                rowIndex >= copiables.Rows.Count)
            {
                return;
            }

            DataGridViewCell celda = copiables.Rows[rowIndex].Cells["SELECCIONAR"];
            bool actual = Convert.ToBoolean(celda.Value ?? false);
            celda.Value = !actual;
            copiables.EndEdit();
        }

        public bool EsFiltroVariasCategoriasSeleccionado()
        {
            return filtrarPorCategorias.SelectedValue != null &&
                int.TryParse(filtrarPorCategorias.SelectedValue.ToString(), out int id) &&
                id == ValorFiltroVariasCategorias;
        }

        public IReadOnlyCollection<int> ObtenerCategoriasFiltroMultiple()
        {
            return filtrarPorCategorias.Tag is HashSet<int> ids
                ? ids.ToList()
                : Array.Empty<int>();
        }

        public void EstablecerCategoriasFiltroMultiple(IEnumerable<int> ids)
        {
            filtrarPorCategorias.Tag = ids
                .Where(id => id > 0)
                .ToHashSet();
        }

        //
        // ASIGNA EL PESO DE CADA COLUMNA DE LA GRID DE COPIABLES
        public void PesosColumnasCopiables()
        {
            AsignarPeso("SELECCIONAR", 6);
            AsignarPeso("NOMBRE", 23);
            AsignarPeso("CONTENIDO", 32);
            AsignarPeso("CATEGORIA", 23);
            AsignarPeso("SUBCATEGORIA", 20);
            AsignarPeso("COPIAR", 7);
            AsignarPeso("LEER", 7);
            AsignarPeso("EDITAR", 7);
            AsignarPeso("ELIMINAR", 7);
        }

        private void AsegurarColumnaSeleccion()
        {
            if (!copiables.Columns.Contains("SELECCIONAR"))
            {
                DataGridViewCheckBoxColumn seleccion = new DataGridViewCheckBoxColumn
                {
                    Name = "SELECCIONAR",
                    HeaderText = "",
                    ReadOnly = false,
                    ThreeState = false
                };

                copiables.Columns.Add(seleccion);
            }

            copiables.Columns["SELECCIONAR"].DisplayIndex = 0;
        }

        private void AsignarPeso(string columna, float peso)
        {
            if (copiables.Columns.Contains(columna))
            {
                copiables.Columns[columna].FillWeight = peso;
            }
        }

        private int? ObtenerIdCategoriaFiltro()
        {
            if (filtrarPorCategorias.SelectedIndex <= 0 ||
                filtrarPorCategorias.SelectedValue == null)
            {
                return null;
            }

            return int.TryParse(filtrarPorCategorias.SelectedValue.ToString(), out int id) && id > 0
                ? id
                : null;
        }

        private List<int> ObtenerIdsCategoriaFiltrados(int? idCategoriaFiltro, bool filtraVariasCategorias, List<CategoriaInfo> categorias)
        {
            if (filtraVariasCategorias)
            {
                return ObtenerCategoriasFiltroMultiple()
                    .SelectMany(id => ObtenerCategoriaYDescendientes(id, categorias))
                    .Distinct()
                    .ToList();
            }

            return idCategoriaFiltro.HasValue
                ? ObtenerCategoriaYDescendientes(idCategoriaFiltro.Value, categorias)
                : new List<int>();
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

        private static string CrearParametros(IReadOnlyList<int> ids, string prefijo)
        {
            return string.Join(", ", ids.Select((_, index) => $"{prefijo}{index}"));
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

        private static bool TieneSubcategorias(int idCategoria, List<CategoriaInfo> categorias)
        {
            return categorias.Any(c => c.IdPadre == idCategoria);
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
            return partes.Count == 0 ? "Sin categoría" : string.Join(" / ", partes);
        }

        private static string ObtenerRutaSubcategoria(int idCategoria, int idCategoriaFiltro, List<CategoriaInfo> categorias)
        {
            if (idCategoria == idCategoriaFiltro)
            {
                return "Sin subcategoría";
            }

            List<CategoriaInfo> ruta = ObtenerRutaCategoriaCompleta(idCategoria, categorias);
            int indiceFiltro = ruta.FindIndex(c => c.Id == idCategoriaFiltro);
            if (indiceFiltro < 0 || indiceFiltro == ruta.Count - 1)
            {
                return "Sin subcategoría";
            }

            return string.Join(" / ", ruta.Skip(indiceFiltro + 1).Select(c => c.Nombre));
        }

        private static List<CategoriaInfo> ObtenerRutaCategoriaCompleta(int idCategoria, List<CategoriaInfo> categorias)
        {
            List<CategoriaInfo> ruta = new List<CategoriaInfo>();
            CategoriaInfo? actual = categorias.FirstOrDefault(c => c.Id == idCategoria);
            HashSet<int> visitados = new HashSet<int>();

            while (actual != null && visitados.Add(actual.Id))
            {
                ruta.Add(actual);
                actual = actual.IdPadre.HasValue
                    ? categorias.FirstOrDefault(c => c.Id == actual.IdPadre.Value)
                    : null;
            }

            ruta.Reverse();
            return ruta;
        }

    }
}
