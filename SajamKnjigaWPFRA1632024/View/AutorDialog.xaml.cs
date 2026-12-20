using System.ComponentModel;
using System.Windows;
using SajamKnjigaWPFRA1632024.DTO;

namespace SajamKnjigaWPFRA1632024.View
{
    public partial class AutorDialog : Window
    {
        public AutorDTO AutorData { get; }

        public AutorDialog(AutorDTO? postojeći = null, bool jeIzmena = false)
        {
            InitializeComponent();
            Title = jeIzmena ? "Izmena autora" : "Dodavanje autora";

            AutorData = postojeći == null
                ? new AutorDTO()
                : new AutorDTO
                {
                    Id = postojeći.Id,
                    Ime = postojeći.Ime,
                    Prezime = postojeći.Prezime,
                    DatumRodjenja = postojeći.DatumRodjenja,
                    AdresaId = postojeći.AdresaId,
                    Telefon = postojeći.Telefon,
                    Email = postojeći.Email,
                    BrojLicneKarte = postojeći.BrojLicneKarte,
                    GodineIskustva = postojeći.GodineIskustva
                };

            DataContext = this;
            AutorData.PropertyChanged += (_, _) => PotvrdiButton.IsEnabled = AutorData.IsValid;
            PotvrdiButton.IsEnabled = AutorData.IsValid;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!AutorData.IsValid) return;
            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
