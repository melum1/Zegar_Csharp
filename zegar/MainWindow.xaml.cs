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
using System.Text.Json;
using static System.Net.WebRequestMethods;
using System.Diagnostics;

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
        int _licznik = 0;

        private async void Warszawa_Click(object sender, RoutedEventArgs e)
        {

            string adresZapW = "https://api.open-meteo.com/v1/forecast?latitude=52.2298&longitude=21.0118&current=temperature_2m,relative_humidity_2m"; 
            Stopwatch _stoper = Stopwatch.StartNew(); // Tworzy i od razu uruchamia stoper
            
            try
            {
                TxtStatus.Text = "Pobieram...";
                string odpowiedzW = await _httpClient.GetStringAsync(adresZapW);
                // await czeka dopoki httpClient wezmie odpowiedz z adresZapW
                _stoper.Stop();
                _licznik++;
                TxtLicznik.Text = $"licznik pobrań:{_licznik}";
                TxtWynikPog.Text = odpowiedzW;
                TxtStatus.Text = $"Pobrano o {DateTime.Now:HH:mm:ss}. Powieranie trwało: {_stoper.Elapsed.TotalMilliseconds:F2}";
                
                // f2 zaokrąglanie do 2 miejsc po przycinku
                // total.milisec pokazuje tylko milisekundy
            }
            catch (HttpRequestException)
            {
                TxtWynikPog.Text = "BLĄD POŁĄCZENIA!";
                TxtStatus.Text = "Nie odało się pobrać danych";
            }
            

        }
        private async void London_Click(object sebder, RoutedEventArgs e)
        {
            Stopwatch _stoper = Stopwatch.StartNew();
            string adresZapL = "https://api.open-meteo.com/v1/forecast?latitude=51.5085&longitude=-0.1257&current=temperature_2m,weather_code,wind_speed_10m";
            
            try
            {
                
                TxtStatus.Text = "Pobieram...";
                string odpowiedzL = await _httpClient.GetStringAsync(adresZapL);
                _stoper.Stop();
                _licznik++;
                TxtLicznik.Text = $"licznik pobrań:{_licznik}";
                TxtWynikPog.Text = odpowiedzL;
                TxtStatus.Text = $"Pobrano o {DateTime.Now:HH:mm:ss}. Powieranie trwało: {_stoper.Elapsed.TotalMilliseconds:F2}";
            }
            catch (HttpRequestException)
            {
                TxtWynikPog.Text = "BLĄD POŁĄCZENIA!";
                TxtStatus.Text = "Nie odało się pobrać danych";
            }
        }
        
        private async void GodzinowaL_Click(object sebder, RoutedEventArgs e)
        {
            Stopwatch _stoper = Stopwatch.StartNew();
            string AdresZapGodzinowaL = "https://api.open-meteo.com/v1/forecast?latitude=52.2298&longitude=21.0118&current=temperature_2m,weather_code,wind_speed_10m";

            try
            {
               
                TxtStatus.Text = "Pobieram...";
                string odpowiedzGodzinowaL = await _httpClient.GetStringAsync(AdresZapGodzinowaL);
                _stoper.Stop();
                _licznik++;
                TxtLicznik.Text = $"licznik pobrań:{_licznik}";
                TxtWynikPog.Text = odpowiedzGodzinowaL;
                TxtStatus.Text = $"Pobrano o {DateTime.Now:HH:mm:ss}. Powieranie trwało: {_stoper.Elapsed.TotalMilliseconds:F2}";
            }
            catch 
            {
                TxtWynikPog.Text = "BLĄD POŁĄCZENIA!";
                TxtStatus.Text = "Nie odało się pobrać danych";
            }
        }
        private async void GodzinowaW_Click(object sender, EventArgs e)
        {
            Stopwatch _stoper = Stopwatch.StartNew();
            string AdresZapGodzinowaW = "https://api.open-meteo.com/v1/forecast?latitude=52.2298&longitude=21.0118&hourly=temperature_2m";
            try
            {
                TxtStatus.Text = "Pobieram...";
                string OdpowiedzGodzinowaW =await _httpClient.GetStringAsync(AdresZapGodzinowaW);
                _stoper.Stop();
                _licznik++;
                TxtLicznik.Text = $"licznik pobrań:{_licznik}";
                TxtWynikPog.Text = OdpowiedzGodzinowaW;
                TxtStatus.Text = $"Pobrano o {DateTime.Now:HH:mm:ss}. Powieranie trwało: {_stoper.Elapsed.TotalMilliseconds:F2}";

            }
            catch {
                TxtWynikPog.Text = "BLĄD POŁACZENIA!";
                TxtStatus.Text = "Nie udało się pobrać danych";
            }
        }

    }
}