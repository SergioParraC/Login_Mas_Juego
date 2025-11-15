namespace Login
{
    partial class For_CrearUsuario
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
            this.labelUsuario = new System.Windows.Forms.Label();
            this.textBoxUsuario = new System.Windows.Forms.TextBox();
            this.textBoxContrasegna1 = new System.Windows.Forms.TextBox();
            this.labelConstra = new System.Windows.Forms.Label();
            this.textBoxContrasegna2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonCrear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelUsuario
            // 
            this.labelUsuario.AutoSize = true;
            this.labelUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUsuario.Location = new System.Drawing.Point(25, 27);
            this.labelUsuario.Name = "labelUsuario";
            this.labelUsuario.Size = new System.Drawing.Size(143, 20);
            this.labelUsuario.TabIndex = 0;
            this.labelUsuario.Text = "Nombre de usuario";
            // 
            // textBoxUsuario
            // 
            this.textBoxUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxUsuario.Location = new System.Drawing.Point(187, 26);
            this.textBoxUsuario.Name = "textBoxUsuario";
            this.textBoxUsuario.Size = new System.Drawing.Size(162, 26);
            this.textBoxUsuario.TabIndex = 1;
            // 
            // textBoxContrasegna1
            // 
            this.textBoxContrasegna1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxContrasegna1.Location = new System.Drawing.Point(187, 69);
            this.textBoxContrasegna1.Name = "textBoxContrasegna1";
            this.textBoxContrasegna1.PasswordChar = '*';
            this.textBoxContrasegna1.Size = new System.Drawing.Size(162, 26);
            this.textBoxContrasegna1.TabIndex = 3;
            // 
            // labelConstra
            // 
            this.labelConstra.AutoSize = true;
            this.labelConstra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelConstra.Location = new System.Drawing.Point(70, 70);
            this.labelConstra.Name = "labelConstra";
            this.labelConstra.Size = new System.Drawing.Size(92, 20);
            this.labelConstra.TabIndex = 2;
            this.labelConstra.Text = "Contraseña";
            // 
            // textBoxContrasegna2
            // 
            this.textBoxContrasegna2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxContrasegna2.Location = new System.Drawing.Point(187, 113);
            this.textBoxContrasegna2.Name = "textBoxContrasegna2";
            this.textBoxContrasegna2.PasswordChar = '*';
            this.textBoxContrasegna2.Size = new System.Drawing.Size(162, 26);
            this.textBoxContrasegna2.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Repite contraseña";
            // 
            // buttonCrear
            // 
            this.buttonCrear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCrear.Location = new System.Drawing.Point(169, 158);
            this.buttonCrear.Name = "buttonCrear";
            this.buttonCrear.Size = new System.Drawing.Size(75, 33);
            this.buttonCrear.TabIndex = 6;
            this.buttonCrear.Text = "Crear";
            this.buttonCrear.UseVisualStyleBackColor = true;
            this.buttonCrear.Click += new System.EventHandler(this.buttonCrear_Click);
            // 
            // For_CrearUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 207);
            this.Controls.Add(this.buttonCrear);
            this.Controls.Add(this.textBoxContrasegna2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxContrasegna1);
            this.Controls.Add(this.labelConstra);
            this.Controls.Add(this.textBoxUsuario);
            this.Controls.Add(this.labelUsuario);
            this.Name = "For_CrearUsuario";
            this.Text = "For_CrearUsuario";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelUsuario;
        private System.Windows.Forms.TextBox textBoxUsuario;
        private System.Windows.Forms.TextBox textBoxContrasegna1;
        private System.Windows.Forms.Label labelConstra;
        private System.Windows.Forms.TextBox textBoxContrasegna2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonCrear;
    }
}