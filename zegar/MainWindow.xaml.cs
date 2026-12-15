using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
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
        int _licznik = 0;

        private async void Warszawa_Click(object sender, RoutedEventArgs e)
        {

            string adresZapW = "https://api.open-meteo.com/v1/forecast?latitude=52.2298&longitude=21.0118&current=temperature_2m,wind_speed_10m,weather_code";
            await Wynikpogoda("Warszawa", adresZapW);


        }
        private async void London_Click(object sebder, RoutedEventArgs e)
        {
            
            string adresZapL = "https://api.open-meteo.com/v1/forecast?latitude=51.5085&longitude=-0.1257&current=temperature_2m,weather_code,wind_speed_10m";
            await Wynikpogoda("London",  adresZapL);
            
        }
        private async Task Wynikpogoda(string miasto, string adresUrl)
        {
            Stopwatch stoper = Stopwatch.StartNew();
            var pl = new CultureInfo("pl-PL");
            try
            {
                TxtStatus.Text = "Pobieram..";
                string odpowiedzJson = await _httpClient.GetStringAsync(adresUrl); stoper.Stop();
                TxtStatus.Text = $"Pobrano!. Pobrano o {DateTime.Now:HH:mm:ss}. Pobirranie Trwało: {stoper.Elapsed.TotalMilliseconds:F2}";

                
                

                niewiem dane = JsonSerializer.Deserialize<niewiem>(odpowiedzJson);
                TxtMiasto.Text = miasto;
                TxtTemp.Text = $"{dane.Current.Temp.ToString("0.0", pl)} {dane.CurrentUnits.Temp}";
                TxtPred.Text = $"{dane.Current.WindSpeed.ToString("0.0", pl)} {dane.CurrentUnits.WindSpeed}";
                TxtWynikPog.Text = OpisPogody(dane.Current.WeatherCode);
                
            }
            
            catch {
                TxtWynikPog.Text = "nie odało się pobrać pogody";
            }
        }
            
                private string OpisPogody(int kod)
                {
                    if (kod == 0) return "bazchmurznie ";
                    else if (kod >= 1 && kod <= 3) return "zachmurzenie";
                    else if (kod == 45 || kod == 48) return "mgła";
                    else if (kod >= 61 && kod <= 65) return "deszcz";
                    else if (kod >= 71 && kod <= 75) return "śnieg";
                    else if (kod == 95) return "burza";
                    else return "nieznana pogoda";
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
                string OdpowiedzGodzinowaW = await _httpClient.GetStringAsync(AdresZapGodzinowaW);
                _stoper.Stop();
                _licznik++;
                TxtLicznik.Text = $"licznik pobrań:{_licznik}";
                TxtWynikPog.Text = OdpowiedzGodzinowaW;
                TxtStatus.Text = $"Pobrano o {DateTime.Now:HH:mm:ss}. Powieranie trwało: {_stoper.Elapsed.TotalMilliseconds:F2}";

            }
            catch
            {
                TxtWynikPog.Text = "BLĄD POŁACZENIA!";
                TxtStatus.Text = "Nie udało się pobrać danych";
            }
        }

    }
}