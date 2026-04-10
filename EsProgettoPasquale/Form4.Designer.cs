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
            this.btnEsci = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNumeroUscite = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAggiungi
            // 
            this.btnAggiungi.Location = new System.Drawing.Point(156, 197);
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
            this.label1.Text = "Nome";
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
            // btnEsci
            // 
            this.btnEsci.Location = new System.Drawing.Point(156, 295);
            this.btnEsci.Name = "btnEsci";
            this.btnEsci.Size = new System.Drawing.Size(103, 56);
            this.btnEsci.TabIndex = 7;
            this.btnEsci.Text = "Fai uscire";
            this.btnEsci.UseVisualStyleBackColor = true;
            this.btnEsci.Click += new System.EventHandler(this.btnEsci_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Gold;
            this.label2.Location = new System.Drawing.Point(294, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Attrazione";
            // 
            // txtNumeroUscite
            // 
            this.txtNumeroUscite.Location = new System.Drawing.Point(140, 153);
            this.txtNumeroUscite.Name = "txtNumeroUscite";
            this.txtNumeroUscite.Size = new System.Drawing.Size(140, 22);
            this.txtNumeroUscite.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Gold;
            this.label3.Location = new System.Drawing.Point(156, 134);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Da far scendere";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNumeroUscite);
            this.Controls.Add(this.btnEsci);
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
        private System.Windows.Forms.Button btnEsci;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNumeroUscite;
        private System.Windows.Forms.Label label3;
    }
}