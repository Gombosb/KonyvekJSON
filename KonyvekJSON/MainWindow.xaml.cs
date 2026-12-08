
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace KonyvtarKezelo
{
    public partial class MainWindow : Window
    {
        public class Konyv
        {
            public string cim { get; set; }
            public List<string> szerzok { get; set; }
            public Kiado kiado { get; set; }
            public int oldalszam { get; set; }
            public List<string> kategoriak { get; set; }
            public int ar { get; set; }
            public bool elkeszult { get; set; }

            public Konyv()
            {
                cim = "";
                szerzok = new List<string>();
                kiado = new Kiado();
                kategoriak = new List<string>();
            }

            public Konyv(string cim, List<string> szerzok, Kiado kiado,
                         int oldalszam, List<string> kategoriak,
                         int ar, bool elkeszult)
            {
                this.cim = cim;
                this.szerzok = szerzok;
                this.kiado = kiado;
                this.oldalszam = oldalszam;
                this.kategoriak = kategoriak;
                this.ar = ar;
                this.elkeszult = elkeszult;
            }

            public string szerzokSzoveg
            {
                get { return string.Join(", ", szerzok); }
            }
        }

        public class Kiado
        {
            public string nev { get; set; }
            public int kiadas_ev { get; set; }
            public string orszag { get; set; }

            public Kiado()
            {
                nev = "";
                orszag = "";
            }

            public Kiado(string nev, int kiadas_ev, string orszag)
            {
                this.nev = nev;
                this.kiadas_ev = kiadas_ev;
                this.orszag = orszag;
            }
        }

        public class Kategoria
        {
            public string nev { get; set; }
            public bool kivalasztva { get; set; }

            public Kategoria()
            {
                nev = "";
                kivalasztva = false;
            }

            public Kategoria(string nev, bool kivalasztva)
            {
                this.nev = nev;
                this.kivalasztva = kivalasztva;
            }
        }

        public class KonyvekAdatok
        {
            public List<Konyv> konyvtar { get; set; }

            public KonyvekAdatok()
            {
                konyvtar = new List<Konyv>();
            }
        }

        List<Konyv> konyvek = new List<Konyv>();
        List<Kategoria> kategoriak = new List<Kategoria>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Feldolgozas_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fajlUtvonal = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "C:\\Users\\Gombosb\\source\\repos\\KonyvekJSON\\KonyvekJSON\\konyvek.json");

                string json = File.ReadAllText(fajlUtvonal);

                KonyvekAdatok adatok =
                    JsonSerializer.Deserialize<KonyvekAdatok>(json);

                if (adatok == null || adatok.konyvtar == null)
                {
                    MessageBox.Show("A JSON-fájl nem tartalmaz könyvadatokat.");
                    return;
                }

                konyvek = adatok.konyvtar;

                BooksGrid.ItemsSource = null;
                BooksGrid.ItemsSource = konyvek;

                MessageBox.Show("A könyvek sikeresen betöltődtek!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt a betöltés során: " + ex.Message);
            }
        }
    }
}
