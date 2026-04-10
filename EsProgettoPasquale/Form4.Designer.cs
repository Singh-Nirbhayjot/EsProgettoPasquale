namespace EsProgettoPasquale
{
    partial class Form4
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
            this.btnAggiungi = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lstGestionario = new System.Windows.Forms.ListBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.cmbTipoAttrazione = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnPartenza = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAggiungi
            // 
            this.btnAggiungi.Location = new System.Drawing.Point(156, 187);
            this.btnAggiungi.Name = "btnAggiungi";
            this.btnAggiungi.Size = new System.Drawing.Size(103, 56);
            this.btnAggiungi.TabIndex = 0;
            this.btnAggiungi.Text = "Aggiungi";
            this.btnAggiungi.UseVisualStyleBackColor = true;
            this.btnAggiungi.Click += new System.EventHandler(this.btnAggiungi_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(81, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // lstGestionario
            // 
            this.lstGestionario.FormattingEnabled = true;
            this.lstGestionario.ItemHeight = 16;
            this.lstGestionario.Location = new System.Drawing.Point(423, 18);
            this.lstGestionario.Name = "lstGestionario";
            this.lstGestionario.Size = new System.Drawing.Size(365, 420);
            this.lstGestionario.TabIndex = 2;
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(35, 78);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(140, 22);
            this.txtNome.TabIndex = 3;
            // 
            // cmbTipoAttrazione
            // 
            this.cmbTipoAttrazione.FormattingEnabled = true;
            this.cmbTipoAttrazione.Location = new System.Drawing.Point(242, 78);
            this.cmbTipoAttrazione.Name = "cmbTipoAttrazione";
            this.cmbTipoAttrazione.Size = new System.Drawing.Size(156, 24);
            this.cmbTipoAttrazione.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Gold;
            this.label2.Location = new System.Drawing.Point(294, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "label2";
            // 
            // btnPartenza
            // 
            this.btnPartenza.Location = new System.Drawing.Point(156, 306);
            this.btnPartenza.Name = "btnPartenza";
            this.btnPartenza.Size = new System.Drawing.Size(103, 56);
            this.btnPartenza.TabIndex = 6;
            this.btnPartenza.Text = "Parti";
            this.btnPartenza.UseVisualStyleBackColor = true;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPartenza);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbTipoAttrazione);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lstGestionario);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAggiungi);
            this.Name = "Form4";
            this.Text = "Form4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAggiungi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstGestionario;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.ComboBox cmbTipoAttrazione;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnPartenza;
    }
}