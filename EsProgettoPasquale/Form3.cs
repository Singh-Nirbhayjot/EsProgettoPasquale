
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
    public enum Giostra
    {
        MontagneRuggenti,
        TurboRuota,
        VolodeiPirati
    }
    public struct Persona

    {
        public string nome;
        public Giostra tipo;
        public Persona(string nome, Giostra tipo)
        {
            this.nome = nome;
            this.tipo = tipo;
        }
    }
    public partial class Form3 : Form

    {

        List<Persona> codaMontagneRuggenti = new List<Persona>();
        List<Persona> codaTurboRuota = new List<Persona>();
        List<Persona> codaVoloDeiPirati = new List<Persona>();
        int nMontagneRuggenti = 6;
        int nTurboRuota = 4;
        int nVoloDeiPirati = 8;
        string filepath = "giostre.csv";
        public Form3()
        {
            InitializeComponent();
            cmbGiostre.DataSource = Enum.GetValues(typeof(Giostra));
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
                    if( parti.Length == 2)
                    {
                        string nome = parti[0];
                        if (!Enum.TryParse(parti[1], out Giostra giostra)) continue;
                        if(giostra == Giostra.MontagneRuggenti)
                        {
                            codaMontagneRuggenti.Add(new Persona (nome, giostra));
                        }
                        else if (giostra == Giostra.TurboRuota)
                        {
                            codaTurboRuota.Add(new Persona(nome, giostra));
                        }
                        else
                        {
                            codaVoloDeiPirati.Add(new Persona(nome, giostra));
                        }
                        lstCodaPersone.Items.Add($"Nome: {nome}, Giostra: {giostra}");
                    }
                }
                AggiornaLst();
            }
        }
        private void btn_Aggiungi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("Inserisci un nome valido.");
                return;
            }
            Giostra g = (Giostra)cmbGiostre.SelectedItem;
            Persona p = new Persona(txtNome.Text, g);
            switch (g)

            {
                case Giostra.MontagneRuggenti:
                    codaMontagneRuggenti.Add(p);
                    break;

                case Giostra.TurboRuota:
                    codaTurboRuota.Add(p);
                    break;

                case Giostra.VolodeiPirati:
                    codaVoloDeiPirati.Add(p);
                    break;
            }
            lstCodaPersone.Items.Add($"Nome: {p.nome}, Giostra: {p.tipo}");
            File.AppendAllText(filepath,$"{p.nome},{p.tipo}\n");
            txtNome.Clear();
            AggiornaLst();

        }
        private void AggiornaLst()
        {
            lstCodaPersone.Items.Clear();
            lstCodaPersone.Items.Add("Coda Montagne Ruggenti:");
            foreach (Persona p in codaMontagneRuggenti)
            {
                lstCodaPersone.Items.Add($"Nome: {p.nome}, Giostra: {p.tipo}");
            }
            lstCodaPersone.Items.Add("Coda Turbo Ruota:");
            foreach (Persona p in codaTurboRuota)
            {
                lstCodaPersone.Items.Add($"Nome: {p.nome}, Giostra: {p.tipo}");
            }
            lstCodaPersone.Items.Add("Coda Volo dei Pirati");
            foreach(Persona p in codaVoloDeiPirati)
            {
                lstCodaPersone.Items.Add($"Nome : {p.nome}, Giostra: {p.tipo}");
            }
        }
        private void btnAvviaGiostra_Click(object sender, EventArgs e)
        {
            int daRimuoveremr = Math.Min(nMontagneRuggenti, codaMontagneRuggenti.Count);
            for (int i = 0; i < daRimuoveremr; i++)
            {
                codaMontagneRuggenti.RemoveAt(0);
            }
            MessageBox.Show($"Avviata Montagne ruggenti con {daRimuoveremr}");

            int daRimuoveretr = Math.Min(nTurboRuota, codaTurboRuota.Count);
            for (int i = 0; i < daRimuoveretr; i++)
            {
                codaTurboRuota.RemoveAt(0);
            }
            MessageBox.Show($"Avviata Turbo ruota");

            int daRimuoverevp = Math.Min(nVoloDeiPirati, codaVoloDeiPirati.Count);
            for (int i = 0; i < daRimuoverevp; i++)
            {
                codaVoloDeiPirati.RemoveAt(0);
            }
            MessageBox.Show($"Avviata Volo dei Pirati");

            AggiornaLst();
        }

    }

}