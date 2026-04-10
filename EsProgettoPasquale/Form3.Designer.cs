namespace EsProgettoPasquale
{
    partial class Form3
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
            this.txtNome = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbGiostre = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Aggiungi = new System.Windows.Forms.Button();
            this.btnAvviaGiostra = new System.Windows.Forms.Button();
            this.lstCodaPersone = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(75, 78);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(179, 22);
            this.txtNome.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(112, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nome visitatore";
            // 
            // cmbGiostre
            // 
            this.cmbGiostre.FormattingEnabled = true;
            this.cmbGiostre.Location = new System.Drawing.Point(75, 142);
            this.cmbGiostre.Name = "cmbGiostre";
            this.cmbGiostre.Size = new System.Drawing.Size(179, 24);
            this.cmbGiostre.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Gold;
            this.label2.Location = new System.Drawing.Point(112, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tipo di giostra";
            // 
            // btn_Aggiungi
            // 
            this.btn_Aggiungi.Location = new System.Drawing.Point(103, 206);
            this.btn_Aggiungi.Name = "btn_Aggiungi";
            this.btn_Aggiungi.Size = new System.Drawing.Size(128, 50);
            this.btn_Aggiungi.TabIndex = 4;
            this.btn_Aggiungi.Text = "Aggiungi in coda";
            this.btn_Aggiungi.UseVisualStyleBackColor = true;
            this.btn_Aggiungi.Click += new System.EventHandler(this.btn_Aggiungi_Click);
            // 
            // btnAvviaGiostra
            // 
            this.btnAvviaGiostra.Location = new System.Drawing.Point(103, 318);
            this.btnAvviaGiostra.Name = "btnAvviaGiostra";
            this.btnAvviaGiostra.Size = new System.Drawing.Size(128, 50);
            this.btnAvviaGiostra.TabIndex = 5;
            this.btnAvviaGiostra.Text = "Avvia giostra";
            this.btnAvviaGiostra.UseVisualStyleBackColor = true;
            this.btnAvviaGiostra.Click += new System.EventHandler(this.btnAvviaGiostra_Click);
            // 
            // lstCodaPersone
            // 
            this.lstCodaPersone.FormattingEnabled = true;
            this.lstCodaPersone.ItemHeight = 16;
            this.lstCodaPersone.Location = new System.Drawing.Point(348, 59);
            this.lstCodaPersone.Name = "lstCodaPersone";
            this.lstCodaPersone.Size = new System.Drawing.Size(445, 388);
            this.lstCodaPersone.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Gold;
            this.label3.Location = new System.Drawing.Point(233, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(252, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "GESTIONE GIOSTRE";
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lstCodaPersone);
            this.Controls.Add(this.btnAvviaGiostra);
            this.Controls.Add(this.btn_Aggiungi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbGiostre);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNome);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbGiostre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Aggiungi;
        private System.Windows.Forms.Button btnAvviaGiostra;
        private System.Windows.Forms.ListBox lstCodaPersone;
        private System.Windows.Forms.Label label3;
    }
}