using System.Windows;
using SajamKnjigaWPFRA1632024.DTO;

namespace SajamKnjigaWPFRA1632024.View
{
    public partial class KnjigaDialog : Window
    {
        public KnjigaDTO KnjigaData { get; }

        public KnjigaDialog(KnjigaDTO? postojeća = null, bool jeIzmena = false)
        {
            InitializeComponent();
            Title = jeIzmena ? "Izmena knjige" : "Dodavanje knjige";

            KnjigaData = postojeća == null
                ? new KnjigaDTO()
                : new KnjigaDTO
                {
                    Id = postojeća.Id,
                    ISBN = postojeća.ISBN,
                    Naziv = postojeća.Naziv,
                    Zanr = postojeća.Zanr,
                    GodinaIzdanja = postojeća.GodinaIzdanja,
                    Cena = postojeća.Cena,
                    BrojStrana = postojeća.BrojStrana,
                    IzdavacId = postojeća.IzdavacId
                };

            DataContext = this;
            KnjigaData.PropertyChanged += (_, _) => PotvrdiButton.IsEnabled = KnjigaData.IsValid;
            PotvrdiButton.IsEnabled = KnjigaData.IsValid;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!KnjigaData.IsValid) return;
            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
