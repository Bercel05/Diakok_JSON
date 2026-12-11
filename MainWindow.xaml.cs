using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.Json;
using System.Linq.Expressions;
using System.Text.Encodings.Web;

namespace Diakok_JSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            try
            {
                string Diakokstring = File.ReadAllText("diakok.json");
                diakok = JsonSerializer.Deserialize<List<Diak>>(Diakokstring);
                DiakDataGrid.ItemsSource = diakok;
            }
            catch (Exception e)
            {
                MessageBox.Show($"Hiba történt a diákok betöltésekor: {e.Message}");
            }
        }
        private void Kiir()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void AddDiak_Click(object sender, RoutedEventArgs e)
        {
            Diak uj = new Diak(new Nev(KeresztnévTextBox.Text, VezeteknevTextBox.Text), TelefonszámTextBox.Text, EmailcímTextBox.Text, int.Parse(ZsebpénzTextBox.Text), TelefonTipusaComboBox.Text);
            diakok.Add(uj);
            DiakDataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok);
            File.WriteAllText("diakok.json", fajlba);
        }
        private void DeleteDiak_Click(object sender, RoutedEventArgs e)
        {
            if (DiakDataGrid.SelectedItem is Diak)
            {
                var d = DiakDataGrid.SelectedItem as Diak;
                diakok.Remove(d);
                DiakDataGrid.Items.Refresh();
                Kiir();
            }

        }
        private void ChooseDiak_Click(object sender, RoutedEventArgs e)
        {
            if (DiakDataGrid.SelectedItem is Diak)
            {
                var d = DiakDataGrid.SelectedItem as Diak;
                KeresztnévTextBox.Text = d.név.keresztnév;
                VezeteknevTextBox.Text = d.név.vezetéknév;
                TelefonszámTextBox.Text = d.telefonszám;
                EmailcímTextBox.Text = d.emailcím;
                ZsebpénzTextBox.Text = d.zsebpénz.ToString();
                TelefonTipusaComboBox.Text = d.telefonTípus;
            }
        }
        

        private void Modositas(object sender, RoutedEventArgs e)
        {
            var d = DiakDataGrid.SelectedItem as Diak;
            d.név.keresztnév = KeresztnévTextBox.Text;
            d.név.vezetéknév = VezeteknevTextBox.Text;
            d.telefonszám = TelefonszámTextBox.Text;
            d.emailcím = EmailcímTextBox.Text;
            d.zsebpénz = int.Parse(ZsebpénzTextBox.Text);
            d.telefonTípus = TelefonTipusaComboBox.Text;
            DiakDataGrid.Items.Refresh();
            Kiir();
        }
    }
}
