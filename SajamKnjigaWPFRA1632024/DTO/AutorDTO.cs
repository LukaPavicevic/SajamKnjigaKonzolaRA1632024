using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjigaWPFRA1632024.Model;

namespace SajamKnjigaWPFRA1632024.DTO
{
    public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _ime = string.Empty;
        private string _prezime = string.Empty;
        private DateTime _datumRodjenja = DateTime.Today.AddYears(-30);
        private int _adresaId = 1;
        private string _telefon = string.Empty;
        private string _email = string.Empty;
        private string _brojLicneKarte = string.Empty;
        private int _godineIskustva;

        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string Ime { get => _ime; set { _ime = value; OnPropertyChanged(); } }
        public string Prezime { get => _prezime; set { _prezime = value; OnPropertyChanged(); } }
        public DateTime DatumRodjenja { get => _datumRodjenja; set { _datumRodjenja = value; OnPropertyChanged(); } }
        public int AdresaId { get => _adresaId; set { _adresaId = value; OnPropertyChanged(); } }
        public string Telefon { get => _telefon; set { _telefon = value; OnPropertyChanged(); } }
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }
        public string BrojLicneKarte { get => _brojLicneKarte; set { _brojLicneKarte = value; OnPropertyChanged(); } }
        public int GodineIskustva { get => _godineIskustva; set { _godineIskustva = value; OnPropertyChanged(); } }

        public string Error => string.Empty;

        public string this[string columnName] => columnName switch
        {
            nameof(Ime) when string.IsNullOrWhiteSpace(Ime) => "Obavezno polje",
            nameof(Prezime) when string.IsNullOrWhiteSpace(Prezime) => "Obavezno polje",
            nameof(BrojLicneKarte) when string.IsNullOrWhiteSpace(BrojLicneKarte) => "Obavezno polje",
            nameof(Telefon) when string.IsNullOrWhiteSpace(Telefon) => "Obavezno polje",
            nameof(Email) when string.IsNullOrWhiteSpace(Email) || !Email.Contains("@") => "Neispravan email",
            nameof(GodineIskustva) when GodineIskustva < 0 => "Mora biti >= 0",
            _ => string.Empty
        };

        public bool IsValid =>
            string.IsNullOrEmpty(this[nameof(Ime)]) &&
            string.IsNullOrEmpty(this[nameof(Prezime)]) &&
            string.IsNullOrEmpty(this[nameof(BrojLicneKarte)]) &&
            string.IsNullOrEmpty(this[nameof(Telefon)]) &&
            string.IsNullOrEmpty(this[nameof(Email)]) &&
            string.IsNullOrEmpty(this[nameof(GodineIskustva)]);

        public Autor ToAutor() => new Autor
        {
            Id = Id,
            Ime = Ime.Trim(),
            Prezime = Prezime.Trim(),
            DatumRodjenja = DateOnly.FromDateTime(DatumRodjenja),
            AdresaId = AdresaId,
            Telefon = Telefon.Trim(),
            Email = Email.Trim(),
            BrojLicneKarte = BrojLicneKarte.Trim(),
            GodineIskustva = GodineIskustva
        };

        public static AutorDTO FromAutor(Autor a) => new AutorDTO
        {
            Id = a.Id,
            Ime = a.Ime,
            Prezime = a.Prezime,
            DatumRodjenja = a.DatumRodjenja.ToDateTime(TimeOnly.MinValue),
            AdresaId = a.AdresaId,
            Telefon = a.Telefon,
            Email = a.Email,
            BrojLicneKarte = a.BrojLicneKarte,
            GodineIskustva = a.GodineIskustva
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
