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
        CasaDellleIllusioni,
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
        List<persona> codaStanzaSpecchi = new List<persona>();
        List<persona> codaCasaIllusioni = new List<persona>();
        List<persona> codaTunnelStelle = new List<persona>();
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
                            codaStanzaSpecchi.Add(new persona(nome, attrazione));
                        }
                        else if (attrazione == Attrazioni.CasaDellleIllusioni)
                        { 
                            codaCasaIllusioni.Add(new persona(nome, attrazione));
                        }
                        else
                        {
                            codaTunnelStelle.Add(new persona(nome, attrazione));
                        }
                        lstGestionario.Items.Add($"Nome: {nome}, Attrazione: {attrazione}");
                    }
                }
                AggiornaList();
            }
        }
        private void AggiornaLst()
        {
            lstGestionario.Items.Clear();
            lstGestionario.Items.Add("Coda Stanza degli Specchi:");
            foreach (persona p in codaStanzaSpecchi)
            {
                lstGestionario.Items.Add($"Nome: {p.nome}, Attrazione: {p.attrazione}");
            
            lstGestionario.Items.Add("Coda Casa delle Illusioni:");
            foreach (persona p in codaCasaIllusioni)
            {
                lstGestionario.Items.Add($"Nome: {p.nome}, Attrazione: {p.attrazione}");
            }
            lstGestionario.Items.Add("Coda Tunnel delle Stelle:");
            foreach (persona p in codaTunnelStelle)
            {
                lstGestionario.Items.Add($"Nome : {p.nome}, Attrazione: {p.attrazione}");
            }
        }
        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            string nome;
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("Inserisci un nome");
                return;
            }


        }
    }
}
