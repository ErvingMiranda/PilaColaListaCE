namespace WFCola
{
    partial class Form1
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
            this.btnEncolar = new System.Windows.Forms.Button();
            this.btnAtender = new System.Windows.Forms.Button();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.cmbTipoSolictud = new System.Windows.Forms.ComboBox();
            this.txtUsuarioID = new System.Windows.Forms.TextBox();
            this.lstCola = new System.Windows.Forms.ListBox();
            this.lstHistorial = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEncolar
            // 
            this.btnEncolar.Location = new System.Drawing.Point(175, 317);
            this.btnEncolar.Name = "btnEncolar";
            this.btnEncolar.Size = new System.Drawing.Size(75, 23);
            this.btnEncolar.TabIndex = 0;
            this.btnEncolar.Text = "Encolar";
            this.btnEncolar.UseVisualStyleBackColor = true;
            this.btnEncolar.Click += new System.EventHandler(this.btnEncolar_Click_1);
            // 
            // btnAtender
            // 
            this.btnAtender.Location = new System.Drawing.Point(256, 318);
            this.btnAtender.Name = "btnAtender";
            this.btnAtender.Size = new System.Drawing.Size(75, 23);
            this.btnAtender.TabIndex = 1;
            this.btnAtender.Text = "Atender";
            this.btnAtender.UseVisualStyleBackColor = true;
            this.btnAtender.Click += new System.EventHandler(this.btnAtender_Click_1);
            // 
            // lblMensaje
            // 
            this.lblMensaje.AutoSize = true;
            this.lblMensaje.Location = new System.Drawing.Point(356, 318);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(35, 13);
            this.lblMensaje.TabIndex = 3;
            this.lblMensaje.Text = "label1";
            this.lblMensaje.Click += new System.EventHandler(this.lblMensaje_Click);
            // 
            // cmbTipoSolictud
            // 
            this.cmbTipoSolictud.FormattingEnabled = true;
            this.cmbTipoSolictud.Location = new System.Drawing.Point(48, 360);
            this.cmbTipoSolictud.Name = "cmbTipoSolictud";
            this.cmbTipoSolictud.Size = new System.Drawing.Size(121, 21);
            this.cmbTipoSolictud.TabIndex = 4;
            this.cmbTipoSolictud.SelectedIndexChanged += new System.EventHandler(this.cmbTipoSolictud_SelectedIndexChanged);
            // 
            // txtUsuarioID
            // 
            this.txtUsuarioID.Location = new System.Drawing.Point(48, 320);
            this.txtUsuarioID.Name = "txtUsuarioID";
            this.txtUsuarioID.Size = new System.Drawing.Size(121, 20);
            this.txtUsuarioID.TabIndex = 5;
            // 
            // lstCola
            // 
            this.lstCola.FormattingEnabled = true;
            this.lstCola.Location = new System.Drawing.Point(48, 125);
            this.lstCola.Name = "lstCola";
            this.lstCola.Size = new System.Drawing.Size(513, 186);
            this.lstCola.TabIndex = 6;
            this.lstCola.SelectedIndexChanged += new System.EventHandler(this.lstCola_SelectedIndexChanged);
            // 
            // lstHistorial
            // 
            this.lstHistorial.FormattingEnabled = true;
            this.lstHistorial.Location = new System.Drawing.Point(48, 31);
            this.lstHistorial.Name = "lstHistorial";
            this.lstHistorial.Size = new System.Drawing.Size(473, 82);
            this.lstHistorial.TabIndex = 7;
            this.lstHistorial.SelectedIndexChanged += new System.EventHandler(this.lstHistorial_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(45, 344);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(241, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Seleccione el motivo para encolar y para atender.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstHistorial);
            this.Controls.Add(this.lstCola);
            this.Controls.Add(this.txtUsuarioID);
            this.Controls.Add(this.cmbTipoSolictud);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.btnAtender);
            this.Controls.Add(this.btnEncolar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEncolar;
        private System.Windows.Forms.Button btnAtender;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.ComboBox cmbTipoSolictud;
        private System.Windows.Forms.TextBox txtUsuarioID;
        private System.Windows.Forms.ListBox lstCola;
        private System.Windows.Forms.ListBox lstHistorial;
        private System.Windows.Forms.Label label1;
    }
}

