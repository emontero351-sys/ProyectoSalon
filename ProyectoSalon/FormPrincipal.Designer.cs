namespace ProyectoSalon
{
    partial class FormPrincipal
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
            this.btncita = new System.Windows.Forms.Button();
            this.btndetalle = new System.Windows.Forms.Button();
            this.btnempleado = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btncita
            // 
            this.btncita.Location = new System.Drawing.Point(340, 54);
            this.btncita.Name = "btncita";
            this.btncita.Size = new System.Drawing.Size(108, 35);
            this.btncita.TabIndex = 0;
            this.btncita.Text = "CITA";
            this.btncita.UseVisualStyleBackColor = true;
            this.btncita.Click += new System.EventHandler(this.btncita_Click);
            // 
            // btndetalle
            // 
            this.btndetalle.Location = new System.Drawing.Point(340, 120);
            this.btndetalle.Name = "btndetalle";
            this.btndetalle.Size = new System.Drawing.Size(108, 35);
            this.btndetalle.TabIndex = 1;
            this.btndetalle.Text = "DETALLE";
            this.btndetalle.UseVisualStyleBackColor = true;
            this.btndetalle.Click += new System.EventHandler(this.btndetalle_Click);
            // 
            // btnempleado
            // 
            this.btnempleado.Location = new System.Drawing.Point(340, 192);
            this.btnempleado.Name = "btnempleado";
            this.btnempleado.Size = new System.Drawing.Size(108, 42);
            this.btnempleado.TabIndex = 2;
            this.btnempleado.Text = "EMPLEADO";
            this.btnempleado.UseVisualStyleBackColor = true;
            this.btnempleado.Click += new System.EventHandler(this.btnempleado_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnempleado);
            this.Controls.Add(this.btndetalle);
            this.Controls.Add(this.btncita);
            this.Name = "FormPrincipal";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btncita;
        private System.Windows.Forms.Button btndetalle;
        private System.Windows.Forms.Button btnempleado;
    }
}

