namespace IniciosesionLRAJ
{
    partial class Actividad01
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.LBLnombre = new System.Windows.Forms.Label();
            this.LBLapellido = new System.Windows.Forms.Label();
            this.BTNcancelar = new System.Windows.Forms.Button();
            this.TBnombre = new System.Windows.Forms.TextBox();
            this.TBapellido = new System.Windows.Forms.TextBox();
            this.BTaceptar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LBLnombre
            // 
            this.LBLnombre.AutoSize = true;
            this.LBLnombre.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLnombre.ForeColor = System.Drawing.Color.DarkRed;
            this.LBLnombre.Location = new System.Drawing.Point(34, 64);
            this.LBLnombre.Name = "LBLnombre";
            this.LBLnombre.Size = new System.Drawing.Size(110, 31);
            this.LBLnombre.TabIndex = 0;
            this.LBLnombre.Text = "Nombre";
            // 
            // LBLapellido
            // 
            this.LBLapellido.AutoSize = true;
            this.LBLapellido.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLapellido.Location = new System.Drawing.Point(36, 130);
            this.LBLapellido.Name = "LBLapellido";
            this.LBLapellido.Size = new System.Drawing.Size(110, 31);
            this.LBLapellido.TabIndex = 1;
            this.LBLapellido.Text = "Apellido";
            // 
            // BTNcancelar
            // 
            this.BTNcancelar.Font = new System.Drawing.Font("MS Reference Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNcancelar.ForeColor = System.Drawing.Color.Red;
            this.BTNcancelar.Location = new System.Drawing.Point(42, 302);
            this.BTNcancelar.Name = "BTNcancelar";
            this.BTNcancelar.Size = new System.Drawing.Size(182, 45);
            this.BTNcancelar.TabIndex = 2;
            this.BTNcancelar.Text = "Cancelar";
            this.BTNcancelar.UseVisualStyleBackColor = true;
            // 
            // TBnombre
            // 
            this.TBnombre.Location = new System.Drawing.Point(163, 72);
            this.TBnombre.Name = "TBnombre";
            this.TBnombre.Size = new System.Drawing.Size(173, 22);
            this.TBnombre.TabIndex = 3;
            // 
            // TBapellido
            // 
            this.TBapellido.Location = new System.Drawing.Point(163, 135);
            this.TBapellido.Name = "TBapellido";
            this.TBapellido.Size = new System.Drawing.Size(173, 22);
            this.TBapellido.TabIndex = 4;
            this.TBapellido.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // BTaceptar
            // 
            this.BTaceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTaceptar.ForeColor = System.Drawing.Color.LimeGreen;
            this.BTaceptar.Location = new System.Drawing.Point(294, 304);
            this.BTaceptar.Name = "BTaceptar";
            this.BTaceptar.Size = new System.Drawing.Size(211, 42);
            this.BTaceptar.TabIndex = 5;
            this.BTaceptar.Text = "Aceptar";
            this.BTaceptar.UseVisualStyleBackColor = true;
            // 
            // Actividad01
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.BackgroundImage = global::IniciosesionLRAJ.Properties.Resources.descarga__7_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 412);
            this.Controls.Add(this.BTaceptar);
            this.Controls.Add(this.TBapellido);
            this.Controls.Add(this.TBnombre);
            this.Controls.Add(this.BTNcancelar);
            this.Controls.Add(this.LBLapellido);
            this.Controls.Add(this.LBLnombre);
            this.Name = "Actividad01";
            this.Text = "     ";
            this.Load += new System.EventHandler(this.Actividad01_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LBLnombre;
        private System.Windows.Forms.Label LBLapellido;
        private System.Windows.Forms.Button BTNcancelar;
        private System.Windows.Forms.TextBox TBnombre;
        private System.Windows.Forms.TextBox TBapellido;
        private System.Windows.Forms.Button BTaceptar;
    }
}

