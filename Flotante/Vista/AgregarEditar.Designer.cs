namespace Flotante.Vista
{
    partial class AgregarEditar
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
            gb_anadir = new GroupBox();
            label4 = new Label();
            btn_agregarCategoria = new Button();
            cb_categoria = new ComboBox();
            btn_cancelar = new Button();
            btn_agregarEditar = new Button();
            label2 = new Label();
            label1 = new Label();
            txt_contenido = new TextBox();
            txt_nombre = new TextBox();
            gb_anadir.SuspendLayout();
            SuspendLayout();
            // 
            // gb_anadir
            // 
            gb_anadir.Controls.Add(label4);
            gb_anadir.Controls.Add(btn_cancelar);
            gb_anadir.Controls.Add(btn_agregarEditar);
            gb_anadir.Controls.Add(btn_agregarCategoria);
            gb_anadir.Controls.Add(cb_categoria);
            gb_anadir.Controls.Add(label2);
            gb_anadir.Controls.Add(label1);
            gb_anadir.Controls.Add(txt_contenido);
            gb_anadir.Controls.Add(txt_nombre);
            gb_anadir.Location = new Point(12, 12);
            gb_anadir.Name = "gb_anadir";
            gb_anadir.Size = new Size(279, 140);
            gb_anadir.TabIndex = 3;
            gb_anadir.TabStop = false;
            gb_anadir.Text = "Añadir nuevo copiable";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 83);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 8;
            label4.Text = "Categoria:";
            // 
            // btn_agregarCategoria
            // 
            btn_agregarCategoria.Image = Properties.Resources.add2;
            btn_agregarCategoria.Location = new Point(250, 80);
            btn_agregarCategoria.Name = "btn_agregarCategoria";
            btn_agregarCategoria.Size = new Size(23, 23);
            btn_agregarCategoria.TabIndex = 7;
            btn_agregarCategoria.UseVisualStyleBackColor = true;
            // 
            // cb_categoria
            // 
            cb_categoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_categoria.FormattingEnabled = true;
            cb_categoria.Location = new Point(78, 80);
            cb_categoria.Name = "cb_categoria";
            cb_categoria.Size = new Size(166, 23);
            cb_categoria.TabIndex = 6;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Enabled = false;
            btn_cancelar.Image = Properties.Resources.cancelar;
            btn_cancelar.ImageAlign = ContentAlignment.MiddleRight;
            btn_cancelar.Location = new Point(105, 109);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(81, 23);
            btn_cancelar.TabIndex = 5;
            btn_cancelar.Text = "Cencelar";
            btn_cancelar.TextAlign = ContentAlignment.MiddleLeft;
            btn_cancelar.UseVisualStyleBackColor = true;
            // 
            // btn_agregarEditar
            // 
            btn_agregarEditar.Image = Properties.Resources.add2;
            btn_agregarEditar.ImageAlign = ContentAlignment.MiddleRight;
            btn_agregarEditar.Location = new Point(192, 109);
            btn_agregarEditar.Name = "btn_agregarEditar";
            btn_agregarEditar.Size = new Size(81, 23);
            btn_agregarEditar.TabIndex = 4;
            btn_agregarEditar.Text = "Agregar";
            btn_agregarEditar.TextAlign = ContentAlignment.MiddleLeft;
            btn_agregarEditar.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 54);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 3;
            label2.Text = "Contenido:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 25);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 2;
            label1.Text = "Nombre:";
            // 
            // txt_contenido
            // 
            txt_contenido.AllowDrop = true;
            txt_contenido.Location = new Point(78, 51);
            txt_contenido.Multiline = true;
            txt_contenido.Name = "txt_contenido";
            txt_contenido.Size = new Size(195, 23);
            txt_contenido.TabIndex = 1;
            // 
            // txt_nombre
            // 
            txt_nombre.AllowDrop = true;
            txt_nombre.Location = new Point(78, 22);
            txt_nombre.Name = "txt_nombre";
            txt_nombre.Size = new Size(195, 23);
            txt_nombre.TabIndex = 0;
            // 
            // AgregarEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 161);
            Controls.Add(gb_anadir);
            FormBorderStyle = FormBorderStyle.None;
            MinimizeBox = false;
            Name = "AgregarEditar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AgregarEditar";
            gb_anadir.ResumeLayout(false);
            gb_anadir.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gb_anadir;
        private Label label4;
        private Button btn_agregarCategoria;
        private ComboBox cb_categoria;
        private Button btn_cancelar;
        private Button btn_agregarEditar;
        private Label label2;
        private Label label1;
        private TextBox txt_contenido;
        private TextBox txt_nombre;
    }
}