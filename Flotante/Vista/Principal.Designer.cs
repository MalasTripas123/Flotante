namespace Flotante
{
    partial class Principal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            btn_cerrar = new Button();
            dgv_copiables = new DataGridView();
            gb_anadir = new GroupBox();
            label4 = new Label();
            btn_gestionarCategorias = new Button();
            cb_categoria = new ComboBox();
            btn_cancelar = new Button();
            btn_agregarEditar = new Button();
            label2 = new Label();
            label1 = new Label();
            txt_contenido = new TextBox();
            txt_nombre = new TextBox();
            pb_icon = new PictureBox();
            btn_recargar = new Button();
            gb_botones = new GroupBox();
            panel_notificacion = new Panel();
            lbl_notificacion = new Label();
            button1 = new Button();
            cb_filtrarCategoria = new ComboBox();
            label3 = new Label();
            btn_agregarCarpetas = new Button();
            btn_carpetas = new Button();
            label5 = new Label();
            cb_carpetas = new ComboBox();
            flp_mural = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgv_copiables).BeginInit();
            gb_anadir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_icon).BeginInit();
            gb_botones.SuspendLayout();
            panel_notificacion.SuspendLayout();
            SuspendLayout();
            // 
            // btn_cerrar
            // 
            btn_cerrar.Image = (Image)resources.GetObject("btn_cerrar.Image");
            btn_cerrar.ImageAlign = ContentAlignment.MiddleRight;
            btn_cerrar.Location = new Point(12, 717);
            btn_cerrar.Name = "btn_cerrar";
            btn_cerrar.Size = new Size(69, 23);
            btn_cerrar.TabIndex = 0;
            btn_cerrar.Text = "Cerrar";
            btn_cerrar.TextAlign = ContentAlignment.MiddleLeft;
            btn_cerrar.UseVisualStyleBackColor = true;
            btn_cerrar.Click += btn_cerrar_Click;
            // 
            // dgv_copiables
            // 
            dgv_copiables.AllowDrop = true;
            dgv_copiables.AllowUserToAddRows = false;
            dgv_copiables.AllowUserToDeleteRows = false;
            dgv_copiables.AllowUserToResizeColumns = false;
            dgv_copiables.AllowUserToResizeRows = false;
            dgv_copiables.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_copiables.BackgroundColor = Color.FromArgb(192, 192, 255);
            dgv_copiables.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_copiables.Location = new Point(12, 371);
            dgv_copiables.MultiSelect = false;
            dgv_copiables.Name = "dgv_copiables";
            dgv_copiables.ReadOnly = true;
            dgv_copiables.RowHeadersVisible = false;
            dgv_copiables.ScrollBars = ScrollBars.Vertical;
            dgv_copiables.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_copiables.Size = new Size(359, 224);
            dgv_copiables.TabIndex = 1;
            dgv_copiables.CellClick += dgv_copiables_CellClick;
            dgv_copiables.CellContentClick += dgv_copiables_CellContentClick;
            dgv_copiables.DragDrop += dgv_copiables_DragDrop;
            dgv_copiables.DragEnter += dgv_copiables_DragEnter;
            // 
            // gb_anadir
            // 
            gb_anadir.Controls.Add(label4);
            gb_anadir.Controls.Add(btn_gestionarCategorias);
            gb_anadir.Controls.Add(cb_categoria);
            gb_anadir.Controls.Add(btn_cancelar);
            gb_anadir.Controls.Add(btn_agregarEditar);
            gb_anadir.Controls.Add(label2);
            gb_anadir.Controls.Add(label1);
            gb_anadir.Controls.Add(txt_contenido);
            gb_anadir.Controls.Add(txt_nombre);
            gb_anadir.Location = new Point(12, 601);
            gb_anadir.Name = "gb_anadir";
            gb_anadir.Size = new Size(359, 110);
            gb_anadir.TabIndex = 2;
            gb_anadir.TabStop = false;
            gb_anadir.Text = "Añadir nuevo copiable";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(97, 84);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 8;
            label4.Text = "Categoria:";
            // 
            // btn_gestionarCategorias
            // 
            btn_gestionarCategorias.Image = Properties.Resources.Editar_Cian;
            btn_gestionarCategorias.Location = new Point(330, 80);
            btn_gestionarCategorias.Name = "btn_gestionarCategorias";
            btn_gestionarCategorias.Size = new Size(23, 23);
            btn_gestionarCategorias.TabIndex = 7;
            btn_gestionarCategorias.UseVisualStyleBackColor = true;
            btn_gestionarCategorias.Click += btn_gestionarCategorias_Click;
            // 
            // cb_categoria
            // 
            cb_categoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_categoria.FormattingEnabled = true;
            cb_categoria.Location = new Point(164, 80);
            cb_categoria.Name = "cb_categoria";
            cb_categoria.Size = new Size(160, 23);
            cb_categoria.TabIndex = 6;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Enabled = false;
            btn_cancelar.Image = Properties.Resources.cancelar;
            btn_cancelar.ImageAlign = ContentAlignment.MiddleRight;
            btn_cancelar.Location = new Point(6, 51);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(81, 23);
            btn_cancelar.TabIndex = 5;
            btn_cancelar.Text = "Cencelar";
            btn_cancelar.TextAlign = ContentAlignment.MiddleLeft;
            btn_cancelar.UseVisualStyleBackColor = true;
            btn_cancelar.Click += btn_cancelar_Click;
            // 
            // btn_agregarEditar
            // 
            btn_agregarEditar.Image = Properties.Resources.add2;
            btn_agregarEditar.ImageAlign = ContentAlignment.MiddleRight;
            btn_agregarEditar.Location = new Point(6, 21);
            btn_agregarEditar.Name = "btn_agregarEditar";
            btn_agregarEditar.Size = new Size(81, 23);
            btn_agregarEditar.TabIndex = 4;
            btn_agregarEditar.Text = "Agregar";
            btn_agregarEditar.TextAlign = ContentAlignment.MiddleLeft;
            btn_agregarEditar.UseVisualStyleBackColor = true;
            btn_agregarEditar.Click += btn_agregarEditar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 55);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 3;
            label2.Text = "Contenido:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 25);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 2;
            label1.Text = "Nombre:";
            // 
            // txt_contenido
            // 
            txt_contenido.AllowDrop = true;
            txt_contenido.Location = new Point(164, 51);
            txt_contenido.Multiline = true;
            txt_contenido.Name = "txt_contenido";
            txt_contenido.Size = new Size(189, 23);
            txt_contenido.TabIndex = 1;
            txt_contenido.DragDrop += txt_contenido_DragDrop;
            txt_contenido.DragEnter += txt_contenido_DragEnter;
            // 
            // txt_nombre
            // 
            txt_nombre.AllowDrop = true;
            txt_nombre.Location = new Point(164, 22);
            txt_nombre.Name = "txt_nombre";
            txt_nombre.Size = new Size(189, 23);
            txt_nombre.TabIndex = 0;
            txt_nombre.DragDrop += txt_nombre_DragDrop;
            txt_nombre.DragEnter += txt_nombre_DragEnter;
            // 
            // pb_icon
            // 
            pb_icon.Image = Properties.Resources.iconoMomonga;
            pb_icon.Location = new Point(335, -1);
            pb_icon.Name = "pb_icon";
            pb_icon.Size = new Size(50, 50);
            pb_icon.TabIndex = 3;
            pb_icon.TabStop = false;
            pb_icon.Visible = false;
            // 
            // btn_recargar
            // 
            btn_recargar.Image = Properties.Resources.recargar;
            btn_recargar.ImageAlign = ContentAlignment.MiddleRight;
            btn_recargar.Location = new Point(296, 341);
            btn_recargar.Name = "btn_recargar";
            btn_recargar.Size = new Size(75, 23);
            btn_recargar.TabIndex = 6;
            btn_recargar.Text = "Recargar";
            btn_recargar.TextAlign = ContentAlignment.MiddleLeft;
            btn_recargar.UseVisualStyleBackColor = true;
            btn_recargar.Click += txt_recargar_Click;
            // 
            // gb_botones
            // 
            gb_botones.Controls.Add(panel_notificacion);
            gb_botones.Controls.Add(button1);
            gb_botones.Location = new Point(12, -1);
            gb_botones.Name = "gb_botones";
            gb_botones.Size = new Size(359, 42);
            gb_botones.TabIndex = 7;
            gb_botones.TabStop = false;
            // 
            // panel_notificacion
            // 
            panel_notificacion.BackColor = Color.FromArgb(192, 192, 255);
            panel_notificacion.Controls.Add(lbl_notificacion);
            panel_notificacion.Location = new Point(35, 10);
            panel_notificacion.Name = "panel_notificacion";
            panel_notificacion.Size = new Size(324, 29);
            panel_notificacion.TabIndex = 8;
            // 
            // lbl_notificacion
            // 
            lbl_notificacion.AutoSize = true;
            lbl_notificacion.Font = new Font("Segoe UI", 10F);
            lbl_notificacion.Location = new Point(3, 4);
            lbl_notificacion.Name = "lbl_notificacion";
            lbl_notificacion.Size = new Size(15, 19);
            lbl_notificacion.TabIndex = 0;
            lbl_notificacion.Text = "-";
            lbl_notificacion.Visible = false;
            // 
            // button1
            // 
            button1.Image = Properties.Resources.setings;
            button1.Location = new Point(6, 13);
            button1.Name = "button1";
            button1.Size = new Size(23, 23);
            button1.TabIndex = 7;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cb_filtrarCategoria
            // 
            cb_filtrarCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_filtrarCategoria.FormattingEnabled = true;
            cb_filtrarCategoria.Location = new Point(79, 342);
            cb_filtrarCategoria.Name = "cb_filtrarCategoria";
            cb_filtrarCategoria.Size = new Size(211, 23);
            cb_filtrarCategoria.TabIndex = 9;
            cb_filtrarCategoria.SelectedIndexChanged += cb_filtrarCategoria_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 345);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 10;
            label3.Text = "Filtrar por:";
            // 
            // btn_agregarCarpetas
            // 
            btn_agregarCarpetas.Image = Properties.Resources.add_folder_16;
            btn_agregarCarpetas.Location = new Point(319, 47);
            btn_agregarCarpetas.Name = "btn_agregarCarpetas";
            btn_agregarCarpetas.Size = new Size(23, 23);
            btn_agregarCarpetas.TabIndex = 20;
            btn_agregarCarpetas.UseVisualStyleBackColor = true;
            btn_agregarCarpetas.Click += btn_agregarCarpetas_Click;
            // 
            // btn_carpetas
            // 
            btn_carpetas.Image = Properties.Resources.folder;
            btn_carpetas.Location = new Point(348, 47);
            btn_carpetas.Name = "btn_carpetas";
            btn_carpetas.Size = new Size(23, 23);
            btn_carpetas.TabIndex = 19;
            btn_carpetas.UseVisualStyleBackColor = true;
            btn_carpetas.Click += btn_carpetas_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 51);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 18;
            label5.Text = "Carpetas:";
            // 
            // cb_carpetas
            // 
            cb_carpetas.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_carpetas.FormattingEnabled = true;
            cb_carpetas.Location = new Point(74, 47);
            cb_carpetas.Name = "cb_carpetas";
            cb_carpetas.Size = new Size(239, 23);
            cb_carpetas.TabIndex = 17;
            // 
            // flp_mural
            // 
            flp_mural.AllowDrop = true;
            flp_mural.AutoScroll = true;
            flp_mural.BackColor = Color.FromArgb(192, 192, 255);
            flp_mural.BackgroundImageLayout = ImageLayout.Stretch;
            flp_mural.Location = new Point(12, 76);
            flp_mural.Name = "flp_mural";
            flp_mural.Size = new Size(359, 256);
            flp_mural.TabIndex = 16;
            flp_mural.DragDrop += flp_mural_DragDrop;
            flp_mural.DragEnter += flp_mural_DragEnter;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(383, 750);
            Controls.Add(btn_agregarCarpetas);
            Controls.Add(btn_carpetas);
            Controls.Add(btn_cerrar);
            Controls.Add(label5);
            Controls.Add(cb_carpetas);
            Controls.Add(flp_mural);
            Controls.Add(pb_icon);
            Controls.Add(btn_recargar);
            Controls.Add(label3);
            Controls.Add(cb_filtrarCategoria);
            Controls.Add(gb_botones);
            Controls.Add(gb_anadir);
            Controls.Add(dgv_copiables);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Principal";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Principal";
            TopMost = true;
            Load += Form1_Load;
            SizeChanged += Form1_SizeChanged;
            ((System.ComponentModel.ISupportInitialize)dgv_copiables).EndInit();
            gb_anadir.ResumeLayout(false);
            gb_anadir.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb_icon).EndInit();
            gb_botones.ResumeLayout(false);
            panel_notificacion.ResumeLayout(false);
            panel_notificacion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_cerrar;
        private DataGridView dgv_copiables;
        private GroupBox gb_anadir;
        private TextBox txt_nombre;
        private TextBox txt_contenido;
        private Button btn_agregarEditar;
        private Label label2;
        private Label label1;
        private PictureBox pb_icon;
        private Button btn_cancelar;
        private Button btn_recargar;
        private GroupBox gb_botones;
        private Label label4;
        private Button btn_gestionarCategorias;
        private ComboBox cb_categoria;
        private Button button1;
        private ComboBox cb_filtrarCategoria;
        private Label label3;
        private Panel panel_notificacion;
        private Label lbl_notificacion;
        private Button btn_agregarCarpetas;
        private Button btn_carpetas;
        private Label label5;
        private ComboBox cb_carpetas;
        private FlowLayoutPanel flp_mural;
    }
}
