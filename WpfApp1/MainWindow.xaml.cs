using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using utca;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvas();
            dtgAdatok.ItemsSource = Program.adatok;
        }
        private void dtgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            tbxdate.Text = Program.adatok[dtgAdatok.SelectedIndex].Datum.ToString();
            tbxname.Text = Program.adatok[dtgAdatok.SelectedIndex].SoforNeve.ToString();
            tbxpackages.Text = Program.adatok[dtgAdatok.SelectedIndex].CsomagSzam.ToString();
            tbxfogyaszt.Text = Program.adatok[dtgAdatok.SelectedIndex].NapiFogyasztas.ToString();
            tbxkm.Text = Program.adatok[dtgAdatok.SelectedIndex].NapiKilometer.ToString();
        }

        
        private void btnmodosit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.FileName = "gls.txt";

                if (sfd.ShowDialog() == true)
                {
                    StreamWriter sw = new StreamWriter(sfd.FileName);
                    foreach (Adatok auto in Program.adatok)
                    {
                        sw.WriteLine($"{auto.Datum};{auto.SoforNeve};{auto.NapiKilometer};{auto.CsomagSzam};{auto.NapiFogyasztas}");
                    }
                    sw.Close();

                    MessageBox.Show("Sikeres mentés");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        

        private void btnmentes_Click(object sender, RoutedEventArgs e)
        {

        }

        private void NewClick(object sender, RoutedEventArgs e)
        {

        }
    }
    }