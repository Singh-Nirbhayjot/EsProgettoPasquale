namespace EsProgettoPasquale
{
    partial class Form2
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
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbTipoBiglietto = new System.Windows.Forms.ComboBox();
            this.txtNomeVisitatore = new System.Windows.Forms.TextBox();
            this.lstBiglietti = new System.Windows.Forms.ListBox();
            this.btnCerca = new System.Windows.Forms.Button();
            this.btnElimina = new System.Windows.Forms.Button();
            this.btnVisualizza = new System.Windows.Forms.Button();
            this.btnInserisci = new System.Windows.Forms.Button();
            this.txtDataPrenotazione = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(356, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gestione biglietti\r\n";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Gold;
            this.label3.Location = new System.Drawing.Point(134, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Nome del visitatore";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Gold;
            this.label4.Location = new System.Drawing.Point(147, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 18);
            this.label4.TabIndex = 4;
            this.label4.Text = "Tipo di biglietto";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Gold;
            this.label5.Location = new System.Drawing.Point(124, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(164, 18);
            this.label5.TabIndex = 5;
            this.label5.Text = "Data di prenotazione";
            // 
            // cmbTipoBiglietto
            // 
            this.cmbTipoBiglietto.FormattingEnabled = true;
            this.cmbTipoBiglietto.Location = new System.Drawing.Point(118, 164);
            this.cmbTipoBiglietto.Name = "cmbTipoBiglietto";
            this.cmbTipoBiglietto.Size = new System.Drawing.Size(176, 24);
            this.cmbTipoBiglietto.TabIndex = 6;
            // 
            // txtNomeVisitatore
            // 
            this.txtNomeVisitatore.Location = new System.Drawing.Point(118, 90);
            this.txtNomeVisitatore.Name = "txtNomeVisitatore";
            this.txtNomeVisitatore.Size = new System.Drawing.Size(176, 22);
            this.txtNomeVisitatore.TabIndex = 7;
            this.txtNomeVisitatore.TextChanged += new System.EventHandler(this.txtNomeVisitatore_TextChanged);
            // 
            // lstBiglietti
            // 
            this.lstBiglietti.FormattingEnabled = true;
            this.lstBiglietti.HorizontalScrollbar = true;
            this.lstBiglietti.ItemHeight = 16;
            this.lstBiglietti.Location = new System.Drawing.Point(430, 82);
            this.lstBiglietti.Name = "lstBiglietti";
            this.lstBiglietti.Size = new System.Drawing.Size(473, 452);
            this.lstBiglietti.TabIndex = 9;
            // 
            // btnCerca
            // 
            this.btnCerca.Location = new System.Drawing.Point(69, 468);
            this.btnCerca.Name = "btnCerca";
            this.btnCerca.Size = new System.Drawing.Size(120, 66);
            this.btnCerca.TabIndex = 12;
            this.btnCerca.Text = "Cerca";
            this.btnCerca.UseVisualStyleBackColor = true;
            this.btnCerca.Click += new System.EventHandler(this.btnCerca_Click);
            // 
            // btnElimina
            // 
            this.btnElimina.Location = new System.Drawing.Point(232, 468);
            this.btnElimina.Name = "btnElimina";
            this.btnElimina.Size = new System.Drawing.Size(120, 66);
            this.btnElimina.TabIndex = 13;
            this.btnElimina.Text = "Elimina";
            this.btnElimina.UseVisualStyleBackColor = true;
            this.btnElimina.Click += new System.EventHandler(this.btnElimina_Click);
            // 
            // btnVisualizza
            // 
            this.btnVisualizza.Location = new System.Drawing.Point(232, 309);
            this.btnVisualizza.Name = "btnVisualizza";
            this.btnVisualizza.Size = new System.Drawing.Size(120, 66);
            this.btnVisualizza.TabIndex = 14;
            this.btnVisualizza.Text = "Visualizza";
            this.btnVisualizza.UseVisualStyleBackColor = true;
            this.btnVisualizza.Click += new System.EventHandler(this.btnVisualizza_Click);
            // 
            // btnInserisci
            // 
            this.btnInserisci.Location = new System.Drawing.Point(69, 309);
            this.btnInserisci.Name = "btnInserisci";
            this.btnInserisci.Size = new System.Drawing.Size(120, 66);
            this.btnInserisci.TabIndex = 15;
            this.btnInserisci.Text = "Inserisci";
            this.btnInserisci.UseVisualStyleBackColor = true;
            this.btnInserisci.Click += new System.EventHandler(this.btnInserisci_Click);
            // 
            // txtDataPrenotazione
            // 
            this.txtDataPrenotazione.Location = new System.Drawing.Point(118, 247);
            this.txtDataPrenotazione.Name = "txtDataPrenotazione";
            this.txtDataPrenotazione.Size = new System.Drawing.Size(176, 22);
            this.txtDataPrenotazione.TabIndex = 16;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(931, 562);
            this.Controls.Add(this.txtDataPrenotazione);
            this.Controls.Add(this.btnInserisci);
            this.Controls.Add(this.btnVisualizza);
            this.Controls.Add(this.btnElimina);
            this.Controls.Add(this.btnCerca);
            this.Controls.Add(this.lstBiglietti);
            this.Controls.Add(this.txtNomeVisitatore);
            this.Controls.Add(this.cmbTipoBiglietto);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.Text = "Gestione biglietti";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbTipoBiglietto;
        private System.Windows.Forms.TextBox txtNomeVisitatore;
        private System.Windows.Forms.ListBox lstBiglietti;
        private System.Windows.Forms.Button btnCerca;
        private System.Windows.Forms.Button btnElimina;
        private System.Windows.Forms.Button btnVisualizza;
        private System.Windows.Forms.Button btnInserisci;
        private System.Windows.Forms.TextBox txtDataPrenotazione;
    }
}