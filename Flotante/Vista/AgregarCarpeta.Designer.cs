namespace Flotante.Vista
{
    partial class AgregarCarpeta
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
            txt_nombreCarpeta = new TextBox();
            label1 = new Label();
            btn_agregar = new Button();
            btn_cancelar = new Button();
            SuspendLayout();
            // 
            // txt_nombreCarpeta
            // 
            txt_nombreCarpeta.Location = new Point(12, 27);
            txt_nombreCarpeta.Name = "txt_nombreCarpeta";
            txt_nombreCarpeta.Size = new Size(236, 23);
            txt_nombreCarpeta.TabIndex = 0;
            txt_nombreCarpeta.KeyPress += txt_nombreCarpeta_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(131, 15);
            label1.TabIndex = 1;
            label1.Text = "Nombre para la carpeta";
            // 
            // btn_agregar
            // 
            btn_agregar.Image = Properties.Resources.add_folder_16;
            btn_agregar.ImageAlign = ContentAlignment.MiddleRight;
            btn_agregar.Location = new Point(12, 56);
            btn_agregar.Name = "btn_agregar";
            btn_agregar.Size = new Size(75, 23);
            btn_agregar.TabIndex = 2;
            btn_agregar.Text = "Agregar";
            btn_agregar.TextAlign = ContentAlignment.MiddleLeft;
            btn_agregar.UseVisualStyleBackColor = true;
            btn_agregar.Click += btn_agregar_Click;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Image = Properties.Resources.cancelar;
            btn_cancelar.ImageAlign = ContentAlignment.MiddleRight;
            btn_cancelar.Location = new Point(173, 56);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(75, 23);
            btn_cancelar.TabIndex = 3;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.TextAlign = ContentAlignment.MiddleLeft;
            btn_cancelar.UseVisualStyleBackColor = true;
            btn_cancelar.Click += btn_cancelar_Click;
            // 
            // AgregarCarpeta
            // 
            AcceptButton = btn_agregar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(260, 90);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_agregar);
            Controls.Add(label1);
            Controls.Add(txt_nombreCarpeta);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AgregarCarpeta";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AgregarCarpeta";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_nombreCarpeta;
        private Label label1;
        private Button btn_agregar;
        private Button btn_cancelar;
    }
}