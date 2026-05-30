namespace Flotante.Vista
{
    partial class Leer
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
            txt_leer = new TextBox();
            lbl_nombre = new Label();
            btn_reestablecerTamaño = new Button();
            btn_guardar = new Button();
            SuspendLayout();
            // 
            // txt_leer
            // 
            txt_leer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txt_leer.Location = new Point(12, 38);
            txt_leer.Multiline = true;
            txt_leer.Name = "txt_leer";
            txt_leer.Size = new Size(530, 623);
            txt_leer.TabIndex = 0;
            // 
            // lbl_nombre
            // 
            lbl_nombre.AutoSize = true;
            lbl_nombre.Font = new Font("Segoe UI", 11F);
            lbl_nombre.Location = new Point(12, 9);
            lbl_nombre.Name = "lbl_nombre";
            lbl_nombre.Size = new Size(15, 20);
            lbl_nombre.TabIndex = 1;
            lbl_nombre.Text = "-";
            // 
            // btn_reestablecerTamaño
            // 
            btn_reestablecerTamaño.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_reestablecerTamaño.Image = Properties.Resources.icons8_maximizar_la_ventana_16;
            btn_reestablecerTamaño.Location = new Point(518, 5);
            btn_reestablecerTamaño.Name = "btn_reestablecerTamaño";
            btn_reestablecerTamaño.Size = new Size(24, 23);
            btn_reestablecerTamaño.TabIndex = 2;
            btn_reestablecerTamaño.UseVisualStyleBackColor = true;
            btn_reestablecerTamaño.Click += btn_reestablecerTamaño_Click;
            // 
            // btn_guardar
            // 
            btn_guardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_guardar.Image = Properties.Resources.guardar;
            btn_guardar.ImageAlign = ContentAlignment.MiddleRight;
            btn_guardar.Location = new Point(366, 5);
            btn_guardar.Name = "btn_guardar";
            btn_guardar.Size = new Size(146, 23);
            btn_guardar.TabIndex = 3;
            btn_guardar.Text = "Guardar cambios";
            btn_guardar.UseVisualStyleBackColor = true;
            btn_guardar.Click += btn_guardar_Click;
            // 
            // Leer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(554, 673);
            Controls.Add(btn_guardar);
            Controls.Add(btn_reestablecerTamaño);
            Controls.Add(lbl_nombre);
            Controls.Add(txt_leer);
            MinimumSize = new Size(340, 120);
            Name = "Leer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Leer";
            ResizeEnd += Leer_ResizeEnd;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_leer;
        private Label lbl_nombre;
        private Button btn_reestablecerTamaño;
        private Button btn_guardar;
    }
}