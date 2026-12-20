using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjigaWPFRA1632024.Model;

namespace SajamKnjigaWPFRA1632024.DTO
{
    public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _isbn = string.Empty;
        private string _naziv = string.Empty;
        private string _zanr = string.Empty;
        private int _godinaIzdanja = 2024;
        private double _cena;
        private int _brojStrana = 100;
        private int _izdavacId = 1;

        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string ISBN { get => _isbn; set { _isbn = value; OnPropertyChanged(); } }
        public string Naziv { get => _naziv; set { _naziv = value; OnPropertyChanged(); } }
        public string Zanr { get => _zanr; set { _zanr = value; OnPropertyChanged(); } }
        public int GodinaIzdanja { get => _godinaIzdanja; set { _godinaIzdanja = value; OnPropertyChanged(); } }
        public double Cena { get => _cena; set { _cena = value; OnPropertyChanged(); } }
        public int BrojStrana { get => _brojStrana; set { _brojStrana = value; OnPropertyChanged(); } }
        public int IzdavacId { get => _izdavacId; set { _izdavacId = value; OnPropertyChanged(); } }

        public string Error => string.Empty;

        public string this[string columnName] => columnName switch
        {
            nameof(ISBN) when string.IsNullOrWhiteSpace(ISBN) => "Obavezno polje",
            nameof(Naziv) when string.IsNullOrWhiteSpace(Naziv) => "Obavezno polje",
            nameof(Zanr) when string.IsNullOrWhiteSpace(Zanr) => "Obavezno polje",
            nameof(Cena) when Cena < 0 => "Cena ne može biti negativna",
            nameof(GodinaIzdanja) when GodinaIzdanja <= 0 => "Neispravna godina",
            nameof(BrojStrana) when BrojStrana <= 0 => "Mora biti > 0",
            _ => string.Empty
        };

        public bool IsValid =>
            string.IsNullOrEmpty(this[nameof(ISBN)]) &&
            string.IsNullOrEmpty(this[nameof(Naziv)]) &&
            string.IsNullOrEmpty(this[nameof(Zanr)]) &&
            string.IsNullOrEmpty(this[nameof(Cena)]) &&
            string.IsNullOrEmpty(this[nameof(GodinaIzdanja)]) &&
            string.IsNullOrEmpty(this[nameof(BrojStrana)]);

        public Knjiga ToKnjiga() => new Knjiga
        {
            Id = Id,
            ISBN = ISBN.Trim(),
            Naziv = Naziv.Trim(),
            Zanr = Zanr.Trim(),
            GodinaIzdanja = GodinaIzdanja,
            Cena = Cena,
            BrojStrana = BrojStrana,
            IzdavacId = IzdavacId
        };

        public static KnjigaDTO FromKnjiga(Knjiga k) => new KnjigaDTO
        {
            Id = k.Id,
            ISBN = k.ISBN,
            Naziv = k.Naziv,
            Zanr = k.Zanr,
            GodinaIzdanja = k.GodinaIzdanja,
            Cena = k.Cena,
            BrojStrana = k.BrojStrana,
            IzdavacId = k.IzdavacId
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
