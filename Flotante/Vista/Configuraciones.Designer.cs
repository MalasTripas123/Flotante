namespace Flotante.Vista
{
    partial class Configuraciones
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
            cb_posicion = new ComboBox();
            label1 = new Label();
            btn_ok = new Button();
            tb_altura = new TrackBar();
            label2 = new Label();
            chk_iniciarWindows = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)tb_altura).BeginInit();
            SuspendLayout();
            // 
            // cb_posicion
            // 
            cb_posicion.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_posicion.FormattingEnabled = true;
            cb_posicion.Location = new Point(12, 27);
            cb_posicion.Name = "cb_posicion";
            cb_posicion.Size = new Size(159, 23);
            cb_posicion.TabIndex = 0;
            cb_posicion.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(183, 30);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 1;
            label1.Text = "Posición";
            // 
            // btn_ok
            // 
            btn_ok.Image = Properties.Resources.verificacion;
            btn_ok.ImageAlign = ContentAlignment.MiddleRight;
            btn_ok.Location = new Point(183, 136);
            btn_ok.Name = "btn_ok";
            btn_ok.Size = new Size(75, 23);
            btn_ok.TabIndex = 2;
            btn_ok.Text = "Aceptar";
            btn_ok.TextAlign = ContentAlignment.MiddleLeft;
            btn_ok.UseVisualStyleBackColor = true;
            btn_ok.Click += btn_ok_Click;
            // 
            // tb_altura
            // 
            tb_altura.Location = new Point(12, 55);
            tb_altura.Name = "tb_altura";
            tb_altura.Size = new Size(159, 45);
            tb_altura.TabIndex = 3;
            tb_altura.Scroll += tb_altura_Scroll;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(183, 64);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 4;
            label2.Text = "Altura";
            //
            // chk_iniciarWindows
            //
            chk_iniciarWindows.AutoSize = true;
            chk_iniciarWindows.Location = new Point(12, 103);
            chk_iniciarWindows.Name = "chk_iniciarWindows";
            chk_iniciarWindows.Size = new Size(127, 19);
            chk_iniciarWindows.TabIndex = 5;
            chk_iniciarWindows.Text = "Iniciar con Windows";
            chk_iniciarWindows.UseVisualStyleBackColor = true;
            chk_iniciarWindows.CheckedChanged += chk_iniciarWindows_CheckedChanged;
            // 
            // Configuraciones
            // 
            AcceptButton = btn_ok;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(270, 171);
            Controls.Add(chk_iniciarWindows);
            Controls.Add(label2);
            Controls.Add(tb_altura);
            Controls.Add(btn_ok);
            Controls.Add(label1);
            Controls.Add(cb_posicion);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Configuraciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Configuraciones";
            ((System.ComponentModel.ISupportInitialize)tb_altura).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cb_posicion;
        private Label label1;
        private Button btn_ok;
        private TrackBar tb_altura;
        private Label label2;
        private CheckBox chk_iniciarWindows;
    }
}
