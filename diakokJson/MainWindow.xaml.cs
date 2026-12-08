using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace diakokJson
{
    public class Diak
    {
        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }
        public string telefonTípus { get; set; }
        public Diak() { }
        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }
    }

    public class Nev
    {
        public string keresztnév { get; set; }
        public string vezetéknév { get; set; }

        public override string ToString()
        {
            return vezetéknév + " " + keresztnév;
        }

        public Nev() { }
        public Nev(string keresztnév, string vezetéknév)
        {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }
    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        List<Diak> diakok = new List<Diak>();
        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            //ha nem így adom meg akkor a debug mappában lévőt olvassa be
            string jsonfile = File.ReadAllText("C:\\Users\\hgery\\source\\repos\\diakokJson\\diakokJson\\diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
            dataGrid.ItemsSource = diakok;
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Nev nev = new Nev(keresztnev.Text, vezeteknev.Text);
                Diak ujdiak = new Diak(nev, telefonszam.Text, emailcim.Text, int.Parse(zsebpenz.Text), telefontipus.Text);
                diakok.Add(ujdiak);
                dataGrid.Items.Refresh();
                //var options = new JsonSerializerOptions { WriteIndented = true, 
                //Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping};
                //string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);
                //File.WriteAllText("diakok.json", fajlba);
                jsonkiiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }
        private void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                diakok.Remove((Diak)dataGrid.SelectedItem);
                dataGrid.Items.Refresh();
                jsonkiiras();
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                try
                {
                    Diak d = (Diak)dataGrid.SelectedItem;
                    d.név.vezetéknév = vezeteknev.Text;
                    d.név.keresztnév = keresztnev.Text;
                    d.telefonszám = telefonszam.Text;
                    d.emailcím = emailcim.Text;
                    d.zsebpénz = int.Parse(zsebpenz.Text);
                    d.telefonTípus = telefontipus.Text;

                    dataGrid.Items.Refresh();
                    jsonkiiras();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                Diak d = (Diak)dataGrid.SelectedItem;
                vezeteknev.Text = d.név.vezetéknév;
                keresztnev.Text = d.név.keresztnév;
                telefonszam.Text = d.telefonszám;
                emailcim.Text = d.emailcím;
                zsebpenz.Text = d.zsebpénz.ToString();
                telefontipus.Text = d.telefonTípus;
            }
        }
    }
}