namespace Vista
{
    partial class FormExito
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
            this.ptbExito = new System.Windows.Forms.PictureBox();
            this.lblCargando = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ptbExito)).BeginInit();
            this.SuspendLayout();
            // 
            // ptbExito
            // 
            this.ptbExito.Location = new System.Drawing.Point(210, 25);
            this.ptbExito.Name = "ptbExito";
            this.ptbExito.Size = new System.Drawing.Size(80, 80);
            this.ptbExito.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptbExito.TabIndex = 0;
            this.ptbExito.TabStop = false;
            // 
            // lblCargando
            // 
            this.lblCargando.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCargando.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblCargando.Location = new System.Drawing.Point(0, 120);
            this.lblCargando.Name = "lblCargando";
            this.lblCargando.Size = new System.Drawing.Size(500, 50);
            this.lblCargando.TabIndex = 1;
            this.lblCargando.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 180);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(500, 30);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormExito
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 250);
            this.ControlBox = false;
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblCargando);
            this.Controls.Add(this.ptbExito);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormExito";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormExito_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptbExito)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private PictureBox ptbExito;
        private Label lblCargando;
        private Label lblSubtitulo;
    }
}