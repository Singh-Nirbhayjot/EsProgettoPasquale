using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace EsProgettoPasquale
{
    public partial class Form2 : Form
    {
        public enum Tipo
        {
            Intero,
            Ridotto,
            Famiglia,
        }

        public struct Biglietti
        {
            public int Numero;
            public string Nome;
            public Tipo Tipo;
            public string DataPrenotazione;

            public Biglietti(int numero, string nome, Tipo tipo, string dataPrenotazione)
            {
                Numero = numero;
                Nome = nome;
                Tipo = tipo;
                DataPrenotazione = dataPrenotazione;
            }
        }

        List<Biglietti> dati = new List<Biglietti>();
        int n = 0;
        string filePath = "biglietti.csv";

        public Form2()
        {
            InitializeComponent();
            cmbTipoBiglietto.DataSource = Enum.GetValues(typeof(Tipo));
            LeggiCSV();
        }

        private void LeggiCSV()
        {
            if (!File.Exists(filePath)) return;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length == 4)
                {
                    if (!int.TryParse(parts[0], out int numero)) continue;
                    string nome = parts[1];
                    if (!Enum.TryParse(parts[2], out Tipo tipo)) continue;
                    string dataPrenotazione = parts[3];

                    dati.Add(new Biglietti(numero, nome, tipo, dataPrenotazione));
                    lstBiglietti.Items.Add($"Numero: {numero.ToString("D4")}, Nome: {nome}, Tipo: {tipo}, Data Prenotazione: {dataPrenotazione}");

                    n = (numero + 1) % 1000;
                    
                }
            }
        }

        private void ScriviCSV()
        {
            List<string> lines = new List<string>();
            foreach (Biglietti b in dati)
            {
                lines.Add($"{b.Numero},{b.Nome},{b.Tipo},{b.DataPrenotazione}");
            }
            File.WriteAllLines(filePath, lines);
            txtNomeVisitatore.Clear();
            txtDataPrenotazione.Clear();

        }

        private void btnInserisci_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNomeVisitatore.Text) || string.IsNullOrEmpty(txtDataPrenotazione.Text))
            {
                MessageBox.Show("Inserisci tutti i campi");
                return;
            }
            if (txtDataPrenotazione.Text.Length != 10 || txtDataPrenotazione.Text[2] != '/' || txtDataPrenotazione.Text[5] != '/')
            {
                MessageBox.Show("Inserisci una data valida (gg/mm/aaaa)");
                return;
            }
            if (DateTime.TryParse(txtDataPrenotazione.Text, out DateTime dataPrenotazione))
            {
                if (dataPrenotazione < DateTime.Now)
                {
                    MessageBox.Show("La data di prenotazione non può essere nel passato");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Inserisci una data valida (gg/mm/aaaa)");
                return;
            }

            Biglietti nuovo = new Biglietti(n, txtNomeVisitatore.Text, (Tipo)cmbTipoBiglietto.SelectedIndex, txtDataPrenotazione.Text);
            dati.Add(nuovo);
            lstBiglietti.Items.Add($"Numero: {n.ToString("D4")}, Nome: {nuovo.Nome}, Tipo: {nuovo.Tipo}, Data Prenotazione: {nuovo.DataPrenotazione}");

            n = (n + 1) % 1000;

            ScriviCSV();
        }
        private void btnVisualizza_Click(object sender, EventArgs e)
        {
            lstBiglietti.Items.Clear();
            foreach (Biglietti b in dati)
            {
                lstBiglietti.Items.Add($"Numero: {b.Numero}, Nome: {b.Nome}, Tipo: {b.Tipo}, Data Prenotazione: {b.DataPrenotazione}");
            }
        }

        private void btnCerca_Click(object sender, EventArgs e)
        {
            string nomeCercato = txtNomeVisitatore.Text.ToLower();
            if(string.IsNullOrEmpty(nomeCercato))
            {
                MessageBox.Show("Inserisci il nome del visitatore da cercare");
                return;
            }

            for (int i = 0; i < dati.Count; i++)
            {
                if (dati[i].Nome.ToLower() == nomeCercato)
                { 
                    lstBiglietti.Items.Clear();
                    lstBiglietti.Items.Add($"Numero: {dati[i].Numero.ToString("D4")}, Tipo: {dati[i].Tipo}, Data: {dati[i].DataPrenotazione}");
                    txtNomeVisitatore.Clear();
                    return;
                }
            }
            txtNomeVisitatore.Clear();
            MessageBox.Show("Biglietto non trovato");
        }

        private void btnElimina_Click(object sender, EventArgs e)
        {
            if (lstBiglietti.SelectedIndex != -1) 
            {
                dati.RemoveAt(lstBiglietti.SelectedIndex);
                lstBiglietti.Items.RemoveAt(lstBiglietti.SelectedIndex);
                RinumeraDati();
                ScriviCSV();
                return;
            }

            if (string.IsNullOrEmpty(txtNomeVisitatore.Text))
            {
                MessageBox.Show("Clicca su uno dei biglietti da eliminare oppure inserisci il nome del visitatore");
                return;
            }
            string nomeCercato = txtNomeVisitatore.Text.ToLower();
            for(int i=0; i < dati.Count; i++)
            {
                if (dati[i].Nome.ToLower() == nomeCercato)
                {
                    dati.RemoveAt(i);
                    lstBiglietti.Items.RemoveAt(i);
                    RinumeraDati();
                    ScriviCSV();
                    return;
                }
            }
            MessageBox.Show("Biglietto non trovato");
            RinumeraDati();

        }
        private void RinumeraDati()
        {
            for (int i = 0; i < dati.Count; i++)
            {
                dati[i] = new Biglietti(i, dati[i].Nome, dati[i].Tipo, dati[i].DataPrenotazione);
            }
            n = dati.Count % 1000;
            ScriviCSV();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void txtNomeVisitatore_TextChanged(object sender, EventArgs e)
        {

        }
    }

}