using System.ComponentModel;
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
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using static System.Net.WebRequestMethods;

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

            // Tworzy stoper odświeżający czas
            _stoper = new DispatcherTimer();
            _stoper.Interval = TimeSpan.FromSeconds(30);
            _stoper.Tick += GdyMinieCzas;
            _stoper.Start();
        }
        private void GdyMinieCzas(object sender, EventArgs e)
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
        private readonly HttpClient _httpClient = new();
        private async void Warszawa_Click(object sender, RoutedEventArgs e)
        {
            
            string adresZapW = "https://api.open-meteo.com/v1/forecast?latitude=52.2298&longitude=21.0118&current=temperature_2m,relative_humidity_2m";
            try
            {
                TxtStatus.Text = "Pobieram...";
                string odpowiedzW = await _httpClient.GetStringAsync(adresZapW);
                TxtWynikPog.Text = odpowiedzW;
                TxtStatus.Text = $"Pobrano o {DateTime.Now:HH:mm:ss}";
            }
            catch (HttpRequestException)
            {
                TxtWynikPog.Text = "BLĄD POŁĄCZENIA!";
                TxtStatus.Text = "Nie odało się pobrać danych";
            }

        }
        private async void London_Click(object sebder, RoutedEventArgs e)
        {
            string adresZapL = "https://api.open-meteo.com/v1/forecast?latitude=51.5085&longitude=-0.1257&current=temperature_2m,relative_humidity_2m";
            
            try
            {
                TxtStatus.Text = "Pobieram...";
                string odpowiedzL = await _httpClient.GetStringAsync(adresZapL);
                TxtWynikPog.Text = odpowiedzL;
                TxtStatus.Text = $"Pobrano o{DateTime.Now:HH:mm:ss}";
            }
            catch (HttpRequestException)
            { 
            }
        }

    }
}