namespace EsProgettoPasquale
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGestioneBiglietti = new System.Windows.Forms.Button();
            this.btnGestioneGiostre = new System.Windows.Forms.Button();
            this.btnGestioneAttrazioni = new System.Windows.Forms.Button();
            this.btnChiudiProgramma = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(286, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(232, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Fantasia Park";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Orange;
            this.label2.Location = new System.Drawing.Point(44, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(682, 126);
            this.label2.TabIndex = 1;
            this.label2.Text = resources.GetString("label2.Text");
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGestioneBiglietti
            // 
            this.btnGestioneBiglietti.BackColor = System.Drawing.Color.Navy;
            this.btnGestioneBiglietti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestioneBiglietti.ForeColor = System.Drawing.Color.Orange;
            this.btnGestioneBiglietti.Location = new System.Drawing.Point(57, 221);
            this.btnGestioneBiglietti.Name = "btnGestioneBiglietti";
            this.btnGestioneBiglietti.Size = new System.Drawing.Size(168, 95);
            this.btnGestioneBiglietti.TabIndex = 2;
            this.btnGestioneBiglietti.Text = "Gestione biglietti";
            this.btnGestioneBiglietti.UseVisualStyleBackColor = false;
            this.btnGestioneBiglietti.Click += new System.EventHandler(this.btnGestioneBiglietti_Click);
            // 
            // btnGestioneGiostre
            // 
            this.btnGestioneGiostre.BackColor = System.Drawing.Color.Navy;
            this.btnGestioneGiostre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestioneGiostre.ForeColor = System.Drawing.Color.Orange;
            this.btnGestioneGiostre.Location = new System.Drawing.Point(293, 221);
            this.btnGestioneGiostre.Name = "btnGestioneGiostre";
            this.btnGestioneGiostre.Size = new System.Drawing.Size(168, 95);
            this.btnGestioneGiostre.TabIndex = 3;
            this.btnGestioneGiostre.Text = "Gestione giostre";
            this.btnGestioneGiostre.UseVisualStyleBackColor = false;
            this.btnGestioneGiostre.Click += new System.EventHandler(this.btnGestioneGiostre_Click);
            // 
            // btnGestioneAttrazioni
            // 
            this.btnGestioneAttrazioni.BackColor = System.Drawing.Color.Navy;
            this.btnGestioneAttrazioni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestioneAttrazioni.ForeColor = System.Drawing.Color.Orange;
            this.btnGestioneAttrazioni.Location = new System.Drawing.Point(575, 221);
            this.btnGestioneAttrazioni.Name = "btnGestioneAttrazioni";
            this.btnGestioneAttrazioni.Size = new System.Drawing.Size(168, 95);
            this.btnGestioneAttrazioni.TabIndex = 4;
            this.btnGestioneAttrazioni.Text = "Gestione attrazioni";
            this.btnGestioneAttrazioni.UseVisualStyleBackColor = false;
            this.btnGestioneAttrazioni.Click += new System.EventHandler(this.btnGestioneAttrazioni_Click);
            // 
            // btnChiudiProgramma
            // 
            this.btnChiudiProgramma.BackColor = System.Drawing.Color.Navy;
            this.btnChiudiProgramma.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChiudiProgramma.ForeColor = System.Drawing.Color.Orange;
            this.btnChiudiProgramma.Location = new System.Drawing.Point(293, 358);
            this.btnChiudiProgramma.Name = "btnChiudiProgramma";
            this.btnChiudiProgramma.Size = new System.Drawing.Size(168, 95);
            this.btnChiudiProgramma.TabIndex = 5;
            this.btnChiudiProgramma.Text = "Chiudi programma";
            this.btnChiudiProgramma.UseVisualStyleBackColor = false;
            this.btnChiudiProgramma.Click += new System.EventHandler(this.btnChiudiProgramma_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(813, 465);
            this.Controls.Add(this.btnChiudiProgramma);
            this.Controls.Add(this.btnGestioneAttrazioni);
            this.Controls.Add(this.btnGestioneGiostre);
            this.Controls.Add(this.btnGestioneBiglietti);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Form1";
            this.Text = "Gestionale interno del parco";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGestioneBiglietti;
        private System.Windows.Forms.Button btnGestioneGiostre;
        private System.Windows.Forms.Button btnGestioneAttrazioni;
        private System.Windows.Forms.Button btnChiudiProgramma;
    }
}

