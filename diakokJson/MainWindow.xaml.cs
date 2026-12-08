using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace diakokJson
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public class Diak
    {
        //        {
        //    "név": { "keresztnév": "Anna", "vezetéknév": "Nagy" },
        //    "telefonszám": "+36301234567",
        //    "emailcím": "anna.nagy@example.com",
        //    "zsebpénz": 5000,
        //    "telefonTípus": "android"
        //},
        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }
        public string telefonTípus { get; set; }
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

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("diakok.json");
            //MessageBox.Show(jsonfile);
            List<Diak> diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
        }
    }
}