namespace pryapellidoappstore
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
            txtNombreSorteo = new TextBox();
            CDparticipantes = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            BTNRegistrar = new Button();
            DTPSeleccionarFecha = new DateTimePicker();
            SuspendLayout();
            // 
            // txtNombreSorteo
            // 
            txtNombreSorteo.Location = new Point(167, 39);
            txtNombreSorteo.Name = "txtNombreSorteo";
            txtNombreSorteo.Size = new Size(100, 23);
            txtNombreSorteo.TabIndex = 0;
            // 
            // CDparticipantes
            // 
            CDparticipantes.Location = new Point(167, 193);
            CDparticipantes.Name = "CDparticipantes";
            CDparticipantes.Size = new Size(100, 23);
            CDparticipantes.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 42);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 3;
            label1.Text = "Nombre del sorteo";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 121);
            label2.Name = "label2";
            label2.Size = new Size(91, 15);
            label2.TabIndex = 4;
            label2.Text = "fecha del sorteo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 196);
            label3.Name = "label3";
            label3.Size = new Size(140, 15);
            label3.TabIndex = 5;
            label3.Text = "cantidad de participantes";
            // 
            // BTNRegistrar
            // 
            BTNRegistrar.Location = new Point(120, 265);
            BTNRegistrar.Name = "BTNRegistrar";
            BTNRegistrar.Size = new Size(75, 23);
            BTNRegistrar.TabIndex = 6;
            BTNRegistrar.Text = "registrar";
            BTNRegistrar.UseVisualStyleBackColor = true;
            // 
            // DTPSeleccionarFecha
            // 
            DTPSeleccionarFecha.Location = new Point(167, 121);
            DTPSeleccionarFecha.Name = "DTPSeleccionarFecha";
            DTPSeleccionarFecha.Size = new Size(198, 23);
            DTPSeleccionarFecha.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 347);
            Controls.Add(DTPSeleccionarFecha);
            Controls.Add(BTNRegistrar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(CDparticipantes);
            Controls.Add(txtNombreSorteo);
            Name = "Form1";
            Text = "Frm1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombreSorteo;
        private TextBox CDparticipantes;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button BTNRegistrar;
        private DateTimePicker DTPSeleccionarFecha;
    }
}
