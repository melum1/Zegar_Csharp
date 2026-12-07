using System.ComponentModel;
using System.Globalization;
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
using System.Windows.Threading;

namespace zegar
{

    public partial class MainWindow : Window
    {
        private DispatcherTimer _stoper;
        private bool _czyFormat24h = true;

        // strefa czasowa 
        private TimeZoneInfo _strefaTokio = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");

        public MainWindow()
        {
            InitializeComponent();

            // Ustawia prawdziwą godzinę od razu po uruchomieniu 
            OdswiezCzas();

            // Tworzy stoper odświeżający czas co 1 sekundę
            _stoper = new DispatcherTimer();
            _stoper.Interval = TimeSpan.FromSeconds(30);
            _stoper.Tick += GdyMinieCzas;
            _stoper.Start();
        }
        private void GdyMinieCzas(object sender,EventArgs e)
        {
            OdswiezCzas();
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            _czyFormat24h = !_czyFormat24h;

            if (_czyFormat24h == true)
            {
                BtnFormat.Content = "Przełącz na 12h ";
            }
            else
            {
                BtnFormat.Content = " Przełącz na 24h ";
            }
            OdswiezCzas();
        }
        private void Warszawa_Click(object sender, RoutedEventArgs e)
        {

        }
        private void Briston_Click(object sender, RoutedEventArgs e)
        {

        }
        private void OdswiezCzas()
        {
            DateTime teraz = DateTime.Now;
            DateTime terazTokio = TimeZoneInfo.ConvertTime(teraz, _strefaTokio);

            if (_czyFormat24h == true)
            {
                TxtGodzina.Text = teraz.ToString("HH:mm");
                TxtGodzinaJap.Text = terazTokio.ToString("HH:mm");
            }
            else
            {
                TxtGodzina.Text = teraz.ToString("hh:mm tt");
                TxtGodzinaJap.Text = terazTokio.ToString("hh:mm tt");
            }
            
            TxtData.Text = teraz.ToString("dddd, d MMMM yyyy", new CultureInfo("pl-Pl"));
            TxtDataAng.Text = teraz.ToString("dddd, d MMMM yyyy", new CultureInfo("en-Us"));
        }
    }
}