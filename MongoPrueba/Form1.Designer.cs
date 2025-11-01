namespace MongoPrueba
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            TxtMatricula = new TextBox();
            TxtNombre = new TextBox();
            BtnGuardar = new Button();
            DgvAlumnos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DgvAlumnos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 15);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Matricula";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 44);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // TxtMatricula
            // 
            TxtMatricula.Location = new Point(90, 7);
            TxtMatricula.Name = "TxtMatricula";
            TxtMatricula.Size = new Size(100, 23);
            TxtMatricula.TabIndex = 2;
            // 
            // TxtNombre
            // 
            TxtNombre.Location = new Point(90, 44);
            TxtNombre.Name = "TxtNombre";
            TxtNombre.Size = new Size(100, 23);
            TxtNombre.TabIndex = 3;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(90, 95);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(75, 23);
            BtnGuardar.TabIndex = 4;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            BtnGuardar.Click += BtnGuardar_Click;
            // 
            // DgvAlumnos
            // 
            DgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvAlumnos.Location = new Point(216, 142);
            DgvAlumnos.Name = "DgvAlumnos";
            DgvAlumnos.Size = new Size(398, 121);
            DgvAlumnos.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DgvAlumnos);
            Controls.Add(BtnGuardar);
            Controls.Add(TxtNombre);
            Controls.Add(TxtMatricula);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)DgvAlumnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox TxtMatricula;
        private TextBox TxtNombre;
        private Button BtnGuardar;
        private DataGridView DgvAlumnos;
    }
}
