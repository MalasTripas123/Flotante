namespace Flotante.Vista
{
    partial class GestionarCategorias
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dgv_categorias = new DataGridView();
            btn_agregarEditar = new Button();
            txt_nombre = new TextBox();
            btn_eliminar = new Button();
            btn_cancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_categorias).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 16);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "Categorías";
            // 
            // dgv_categorias
            // 
            dgv_categorias.AllowUserToAddRows = false;
            dgv_categorias.AllowUserToDeleteRows = false;
            dgv_categorias.AllowUserToResizeColumns = false;
            dgv_categorias.AllowUserToResizeRows = false;
            dgv_categorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_categorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_categorias.ColumnHeadersVisible = false;
            dgv_categorias.Location = new Point(12, 41);
            dgv_categorias.MultiSelect = false;
            dgv_categorias.Name = "dgv_categorias";
            dgv_categorias.RowHeadersVisible = false;
            dgv_categorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_categorias.Size = new Size(249, 236);
            dgv_categorias.TabIndex = 1;
            dgv_categorias.CellClick += dgv_categorias_CellClick;
            // 
            // btn_agregarEditar
            // 
            btn_agregarEditar.Image = Properties.Resources.add2;
            btn_agregarEditar.ImageAlign = ContentAlignment.MiddleRight;
            btn_agregarEditar.Location = new Point(186, 283);
            btn_agregarEditar.Name = "btn_agregarEditar";
            btn_agregarEditar.Size = new Size(75, 23);
            btn_agregarEditar.TabIndex = 2;
            btn_agregarEditar.Text = "Agregar";
            btn_agregarEditar.TextAlign = ContentAlignment.MiddleLeft;
            btn_agregarEditar.UseVisualStyleBackColor = true;
            btn_agregarEditar.Click += btn_agregarEditar_Click;
            // 
            // txt_nombre
            // 
            txt_nombre.Location = new Point(12, 283);
            txt_nombre.Name = "txt_nombre";
            txt_nombre.Size = new Size(168, 23);
            txt_nombre.TabIndex = 3;
            // 
            // btn_eliminar
            // 
            btn_eliminar.Image = Properties.Resources.eliminar;
            btn_eliminar.ImageAlign = ContentAlignment.MiddleRight;
            btn_eliminar.Location = new Point(107, 12);
            btn_eliminar.Name = "btn_eliminar";
            btn_eliminar.Size = new Size(154, 23);
            btn_eliminar.TabIndex = 4;
            btn_eliminar.Text = "Eliminar seleccionados";
            btn_eliminar.TextAlign = ContentAlignment.MiddleLeft;
            btn_eliminar.UseVisualStyleBackColor = true;
            btn_eliminar.Click += btn_eliminar_Click;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Image = Properties.Resources.cancelar;
            btn_cancelar.ImageAlign = ContentAlignment.MiddleRight;
            btn_cancelar.Location = new Point(186, 312);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(75, 23);
            btn_cancelar.TabIndex = 5;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.TextAlign = ContentAlignment.MiddleLeft;
            btn_cancelar.UseVisualStyleBackColor = true;
            btn_cancelar.Click += btn_cancelar_Click;
            // 
            // GestionarCategorias
            // 
            AcceptButton = btn_agregarEditar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(273, 344);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_eliminar);
            Controls.Add(txt_nombre);
            Controls.Add(btn_agregarEditar);
            Controls.Add(dgv_categorias);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "GestionarCategorias";
            StartPosition = FormStartPosition.CenterParent;
            Text = "GestionarCategorias";
            TopMost = true;
            Load += GestionarCategorias_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_categorias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgv_categorias;
        private Button btn_agregarEditar;
        private TextBox txt_nombre;
        private Button btn_eliminar;
        private Button btn_cancelar;
    }
}