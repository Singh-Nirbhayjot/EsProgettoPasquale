using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace EsProgettoPasquale
{
    public enum Attrazioni
    {
        StanzaDegliSpecchi,
        CasaDelleIllusioni,
        TunnelDelleStelle,
    }
    public struct persona
    {
        public string nome;
        public Attrazioni attrazione;
        public persona(string nome, Attrazioni attrazione)
        {
            this.nome = nome;
            this.attrazione = attrazione;
        }
    }
    public partial class Form4 : Form
    {
        List<persona> presentiStanzaSpecchi = new List<persona>();
        List<persona> presentiCasaIllusioni = new List<persona>();
        List<persona> presentiTunnelStelle = new List<persona>();
        int nStanzaSpecchi = 10;
        int nCasaIllusioni = 12;
        int nTunnelStelle = 15;
        string filepath = "attrazioni.csv";

        public Form4()
        {
            InitializeComponent();
            cmbTipoAttrazione.DataSource = Enum.GetValues(typeof(Attrazioni));
            LeggiCSV();
        }

        private void LeggiCSV()
        {
            if (File.Exists(filepath))
            {
                string[] linee = File.ReadAllLines(filepath);
                foreach (string linea in linee)
                {
                    string[] parti = linea.Split(',');
                    if (parti.Length == 2)
                    {
                        string nome = parti[0];
                        if (!Enum.TryParse(parti[1], out Attrazioni attrazione)) continue;
                        if (attrazione == Attrazioni.StanzaDegliSpecchi)
                        {
                            presentiStanzaSpecchi.Add(new persona(nome, attrazione));
                        }
                        else if (attrazione == Attrazioni.CasaDelleIllusioni)
                        {
                            presentiCasaIllusioni.Add(new persona(nome, attrazione));
                        }
                        else
                        {
                            presentiTunnelStelle.Add(new persona(nome, attrazione));
                        }
                    }
                }
                AggiornaList();
            }
        }

        private void ScriviCSV()
        {
            List<string> lines = new List<string>();
            foreach (persona p in presentiStanzaSpecchi)
                lines.Add($"{p.nome},{p.attrazione}");
            foreach (persona p in presentiCasaIllusioni)
                lines.Add($"{p.nome},{p.attrazione}");
            foreach (persona p in presentiTunnelStelle)
                lines.Add($"{p.nome},{p.attrazione}");
            File.WriteAllLines(filepath, lines);
        }

        private void AggiornaList()
        {
            lstGestionario.Items.Clear();
            lstGestionario.Items.Add($"Stanza degli Specchi ({presentiStanzaSpecchi.Count}/{nStanzaSpecchi}):");
            foreach (persona p in presentiStanzaSpecchi)
            {
                lstGestionario.Items.Add($"Nome: {p.nome}, Attrazione: {p.attrazione}");
            }
            lstGestionario.Items.Add($"Casa delle Illusioni ({presentiCasaIllusioni.Count}/{nCasaIllusioni}):");
            foreach (persona p in presentiCasaIllusioni)
            {
                lstGestionario.Items.Add($"Nome: {p.nome}, Attrazione: {p.attrazione}");
            }
            lstGestionario.Items.Add($"Tunnel delle Stelle ({presentiTunnelStelle.Count}/{nTunnelStelle}):");
            foreach (persona p in presentiTunnelStelle)
            {
                lstGestionario.Items.Add($"Nome: {p.nome}, Attrazione: {p.attrazione}");
            }
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("Inserisci un nome");
                return;
            }
            Attrazioni a = (Attrazioni)cmbTipoAttrazione.SelectedItem;
            persona p = new persona(txtNome.Text, a);

            if (a == Attrazioni.StanzaDegliSpecchi)
            {
                if (presentiStanzaSpecchi.Count >= nStanzaSpecchi)
                {
                    MessageBox.Show("Capienza massima raggiunta per la Stanza degli Specchi");
                    return;
                }
                presentiStanzaSpecchi.Add(p);
            }
            else if (a == Attrazioni.CasaDelleIllusioni)
            {
                if (presentiCasaIllusioni.Count >= nCasaIllusioni)
                {
                    MessageBox.Show("Capienza massima raggiunta per la Casa delle Illusioni");
                    return;
                }
                presentiCasaIllusioni.Add(p);
            }
            else
            {
                if (presentiTunnelStelle.Count >= nTunnelStelle)
                {
                    MessageBox.Show("Capienza massima raggiunta per il Tunnel delle Stelle");
                    return;
                }
                presentiTunnelStelle.Add(p);
            }

            File.AppendAllText(filepath, $"{p.nome},{p.attrazione}\n");
            txtNome.Clear();
            AggiornaList();
        }

        private void btnEsci_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNumeroUscite.Text) || !int.TryParse(txtNumeroUscite.Text, out int numUscite) || numUscite <= 0)
            {
                MessageBox.Show("Inserisci un numero valido di persone da far uscire");
                return;
            }
            Attrazioni a = (Attrazioni)cmbTipoAttrazione.SelectedItem;

            if (a == Attrazioni.StanzaDegliSpecchi)
            {
                if (presentiStanzaSpecchi.Count == 0)
                {
                    MessageBox.Show("Nessuno è presente nella Stanza degli Specchi");
                    return;
                }
                int daRimuovere = Math.Min(numUscite, presentiStanzaSpecchi.Count);
                for (int i = 0; i < daRimuovere; i++)
                {
                    presentiStanzaSpecchi.RemoveAt(0);
                }
            }
            else if (a == Attrazioni.CasaDelleIllusioni)
            {
                if (presentiCasaIllusioni.Count == 0)
                {
                    MessageBox.Show("Nessuno è presente nella Casa delle Illusioni");
                    return;
                }
                int daRimuovere = Math.Min(numUscite, presentiCasaIllusioni.Count);
                for (int i = 0; i < daRimuovere; i++)
                {
                    presentiCasaIllusioni.RemoveAt(0);
                }
            }
            else
            {
                if (presentiTunnelStelle.Count == 0)
                {
                    MessageBox.Show("Nessuno è presente nel Tunnel delle Stelle");
                    return;
                }
                int daRimuovere = Math.Min(numUscite, presentiTunnelStelle.Count);
                for (int i = 0; i < daRimuovere; i++)
                {
                    presentiTunnelStelle.RemoveAt(0);
                }
            }

            ScriviCSV();
            txtNumeroUscite.Clear();
            AggiornaList();
        }
    }
}